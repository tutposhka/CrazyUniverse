using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using CrazyUniverse.Core;

namespace CrazyUniverse.WPF.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private Repository<CleanerBot> cleaners = new Repository<CleanerBot>();
        private Repository<ExplorerBot> explorers = new Repository<ExplorerBot>();
        private Repository<RepairBot> repairers = new Repository<RepairBot>();
        private Repository<GuardBot> guards = new Repository<GuardBot>();
        private Repository<MedicBot> medics = new Repository<MedicBot>();
        private Repository<ChefBot> chefs = new Repository<ChefBot>();
        private Repository<DeliveryBot> deliveries = new Repository<DeliveryBot>();

        private readonly IWorldStorage defaultStorage;
        private readonly JsonWorldStorage jsonStorage;
        private readonly XmlWorldStorage xmlStorage;
        private readonly SqlWorldStorage sqlStorage;

        private int selectedType;
        private int sortIndex;
        private Robot? selectedRobot;
        private string robotName = "";
        private string searchText = "";
        private string statusMessage = "";

        public string[] Types { get; } =
        {
            "CleanerBot",
            "ExplorerBot",
            "RepairBot",
            "GuardBot",
            "MedicBot",
            "ChefBot",
            "DeliveryBot"
        };

        public string[] SortOptions { get; } =
        {
            "Name A-Z",
            "Battery high first"
        };

        public ObservableCollection<Robot> Robots { get; } =
            new ObservableCollection<Robot>();

        public ObservableCollection<string> Log { get; } =
            new ObservableCollection<string>();

        public string Stats { get; private set; } = "";

        public string StatusMessage
        {
            get { return statusMessage; }
            set
            {
                statusMessage = value;
                Notify(nameof(StatusMessage));
            }
        }

        public RelayCommand AddCommand { get; }
        public RelayCommand RemoveCommand { get; }
        public RelayCommand CrazyCommand { get; }
        public RelayCommand ChargeCommand { get; }
        public RelayCommand ScanCommand { get; }
        public RelayCommand RepairCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainViewModel(
            IWorldStorage defaultStorage,
            JsonWorldStorage jsonStorage,
            XmlWorldStorage xmlStorage,
            SqlWorldStorage sqlStorage)
        {
            this.defaultStorage = defaultStorage;
            this.jsonStorage = jsonStorage;
            this.xmlStorage = xmlStorage;
            this.sqlStorage = sqlStorage;

            AddCommand = new RelayCommand(
                AddRobot,
                () => SelectedType >= 0
                    && SelectedType < Types.Length
                    && !string.IsNullOrWhiteSpace(RobotName)
                    && RobotName.Trim().Length <= 30);

            RemoveCommand = new RelayCommand(
                RemoveRobot,
                () => SelectedRobot != null);

            CrazyCommand = new RelayCommand(
                CrazyAction,
                () => SelectedRobot != null);

            ChargeCommand = new RelayCommand(
                Charge,
                () => SelectedRobot is IChargeable);

            ScanCommand = new RelayCommand(
                Scan,
                () => SelectedRobot is IScan);

            RepairCommand = new RelayCommand(
                Repair,
                () => SelectedRobot != null && FindRepairBot() != null);

            HookLogs();

            cleaners.Add(new CleanerBot("Ash", 100));
            explorers.Add(new ExplorerBot("Pathfinder", 80));
            repairers.Add(new RepairBot("Marvin", 90));
            guards.Add(new GuardBot("Revenant", 70));

            UpdateList();
            StatusMessage = "Active DI storage: " + defaultStorage.GetType().Name;
        }

        private void HookLogs()
        {
            cleaners.Log += text => Log.Add("[Cleaner] " + text);
            explorers.Log += text => Log.Add("[Explorer] " + text);
            repairers.Log += text => Log.Add("[Repair] " + text);
            guards.Log += text => Log.Add("[Guard] " + text);
            medics.Log += text => Log.Add("[Medic] " + text);
            chefs.Log += text => Log.Add("[Chef] " + text);
            deliveries.Log += text => Log.Add("[Delivery] " + text);
        }

        public int SelectedType
        {
            get { return selectedType; }
            set
            {
                if (selectedType == value)
                {
                    return;
                }
                selectedType = value;
                SelectedRobot = null;

                Notify(nameof(SelectedType));
                UpdateList();
            }
        }

        public Robot? SelectedRobot
        {
            get { return selectedRobot; }
            set
            {
                if (selectedRobot == value)
                {
                    return;
                }

                selectedRobot = value;
                Notify(nameof(SelectedRobot));
                UpdateCommands();
            }
        }

        public string RobotName
        {
            get { return robotName; }
            set
            {
                robotName = value;

                Notify(nameof(RobotName));
                AddCommand.RaiseCanExecuteChanged();
            }
        }

        public string SearchText
        {
            get { return searchText; }
            set
            {
                searchText = value;

                Notify(nameof(SearchText));
                UpdateList();
            }
        }

        public int SortIndex
        {
            get { return sortIndex; }
            set
            {
                sortIndex = value;

                Notify(nameof(SortIndex));
                UpdateList();
            }
        }

        private IEnumerable<Robot> GetCurrentRobots()
        {
            if (SelectedType == 0)
            {
                return cleaners.GetAll();
            }

            if (SelectedType == 1)
            {
                return explorers.GetAll();
            }

            if (SelectedType == 2)
            {
                return repairers.GetAll();
            }

            if (SelectedType == 3)
            {
                return guards.GetAll();
            }

            if (SelectedType == 4)
            {
                return medics.GetAll();
            }

            if (SelectedType == 5)
            {
                return chefs.GetAll();
            }

            if (SelectedType == 6)
            {
                return deliveries.GetAll();
            }

            return new List<Robot>();
        }

        public List<Robot> GetAllRobots()
        {
            List<Robot> all = new List<Robot>();
            all.AddRange(cleaners.GetAll());
            all.AddRange(explorers.GetAll());
            all.AddRange(repairers.GetAll());
            all.AddRange(guards.GetAll());
            all.AddRange(medics.GetAll());
            all.AddRange(chefs.GetAll());
            all.AddRange(deliveries.GetAll());

            return all;
        }

        private WorldDto CreateSnapshot()
        {
            WorldDto world = new WorldDto();

            AddGroupToDto(world, cleaners.GetAll(), "Cleaners");
            AddGroupToDto(world, explorers.GetAll(), "Explorers");
            AddGroupToDto(world, repairers.GetAll(), "Repairers");
            AddGroupToDto(world, guards.GetAll(), "Guards");
            AddGroupToDto(world, medics.GetAll(), "Medics");
            AddGroupToDto(world, chefs.GetAll(), "Chefs");
            AddGroupToDto(world, deliveries.GetAll(), "Deliveries");

            return world;
        }

        private void AddGroupToDto(WorldDto world, IEnumerable<Robot> robots, string groupName)
        {
            foreach (Robot r in robots)
            {
                world.Robots.Add(new RobotDto
                {
                    Id = r.Id,
                    Type = r.GetType().Name,
                    Name = r.Name,
                    Battery = r.Battery,
                    Reactions = r.Reactions,
                    Group = groupName
                });
            }
        }

        private void RestoreFromDto(WorldDto world)
        {
            Repository<CleanerBot> newCleaners = new Repository<CleanerBot>();
            Repository<ExplorerBot> newExplorers = new Repository<ExplorerBot>();
            Repository<RepairBot> newRepairers = new Repository<RepairBot>();
            Repository<GuardBot> newGuards = new Repository<GuardBot>();
            Repository<MedicBot> newMedics = new Repository<MedicBot>();
            Repository<ChefBot> newChefs = new Repository<ChefBot>();
            Repository<DeliveryBot> newDeliveries = new Repository<DeliveryBot>();

            foreach (RobotDto dto in world.Robots)
            {
                if (dto.Type == "CleanerBot")
                {
                    newCleaners.Add(new CleanerBot(dto.Id, dto.Name, dto.Battery, dto.Reactions));
                }
                else if (dto.Type == "ExplorerBot")
                {
                    newExplorers.Add(new ExplorerBot(dto.Id, dto.Name, dto.Battery, dto.Reactions));
                }
                else if (dto.Type == "RepairBot")
                {
                    newRepairers.Add(new RepairBot(dto.Id, dto.Name, dto.Battery, dto.Reactions));
                }
                else if (dto.Type == "GuardBot")
                {
                    newGuards.Add(new GuardBot(dto.Id, dto.Name, dto.Battery, dto.Reactions));
                }
                else if (dto.Type == "MedicBot")
                {
                    newMedics.Add(new MedicBot(dto.Id, dto.Name, dto.Battery, dto.Reactions));
                }
                else if (dto.Type == "ChefBot")
                {
                    newChefs.Add(new ChefBot(dto.Id, dto.Name, dto.Battery, dto.Reactions));
                }
                else if (dto.Type == "DeliveryBot")
                {
                    newDeliveries.Add(new DeliveryBot(dto.Id, dto.Name, dto.Battery, dto.Reactions));
                }
            }

            cleaners = newCleaners;
            explorers = newExplorers;
            repairers = newRepairers;
            guards = newGuards;
            medics = newMedics;
            chefs = newChefs;
            deliveries = newDeliveries;

            Log.Clear();
            HookLogs();
            SelectedRobot = null;
            UpdateList();
        }

        public async Task SaveToFileAsync(string path)
        {
            try
            {
                IWorldStorage storage = Path.GetExtension(path).ToLower() == ".xml"
                    ? xmlStorage
                    : jsonStorage;

                WorldDto snapshot = CreateSnapshot();
                await storage.SaveAsync(snapshot, path);
                StatusMessage = "Saved to " + Path.GetFileName(path);
            }
            catch (Exception ex)
            {
                StatusMessage = "Save failed: " + ex.Message;
            }
        }

        public async Task LoadFromFileAsync(string path)
        {
            try
            {
                IWorldStorage storage = Path.GetExtension(path).ToLower() == ".xml"
                    ? xmlStorage
                    : jsonStorage;

                WorldDto loaded = await storage.LoadAsync(path);
                RestoreFromDto(loaded);
                StatusMessage = "Loaded from " + Path.GetFileName(path);
            }
            catch (Exception ex)
            {
                StatusMessage = "Load failed: " + ex.Message;
            }
        }

        public async Task SaveToDbAsync()
        {
            try
            {
                WorldDto snapshot = CreateSnapshot();
                await sqlStorage.SaveAsync(snapshot, "");
                StatusMessage = "Saved to LocalDB";
            }
            catch (Exception ex)
            {
                StatusMessage = "DB save failed: " + ex.Message;
            }
        }

        public async Task LoadFromDbAsync()
        {
            try
            {
                WorldDto loaded = await sqlStorage.LoadAsync("");
                RestoreFromDto(loaded);
                StatusMessage = "Loaded from LocalDB";
            }
            catch (Exception ex)
            {
                StatusMessage = "DB load failed: " + ex.Message;
            }
        }

        private void UpdateList()
        {
            Robot? oldSelection = SelectedRobot;
            string search = SearchText.Trim().ToLower();
            var result = GetCurrentRobots()
                .Where(r => r.Name.ToLower().Contains(search));

            if (SortIndex == 1)
            {
                result = result.OrderByDescending(r => r.Battery);
            }
            else
            {
                result = result.OrderBy(r => r.Name);
            }

            List<Robot> found = result.ToList();

            Robots.Clear();
            foreach (Robot robot in found)
            {
                Robots.Add(robot);
            }

            if (oldSelection != null && Robots.Contains(oldSelection))
            {
                SelectedRobot = oldSelection;
            }
            else
            {
                SelectedRobot = null;
            }

            var groups = GetAllRobots()
                .GroupBy(r => r.GetType().Name);

            Stats = "";
            foreach (var group in groups)
            {
                Stats += group.Key + ": " + group.Count()
                    + Environment.NewLine;
            }

            if (Stats == "")
            {
                Stats = "No robots";
            }

            Notify(nameof(Stats));
            UpdateCommands();
        }

        private void AddRobot()
        {
            string name = RobotName.Trim();
            if (SelectedType == 0)
            {
                cleaners.Add(new CleanerBot(name, 100));
            }
            else if (SelectedType == 1)
            {
                explorers.Add(new ExplorerBot(name, 100));
            }
            else if (SelectedType == 2)
            {
                repairers.Add(new RepairBot(name, 100));
            }
            else if (SelectedType == 3)
            {
                guards.Add(new GuardBot(name, 100));
            }
            else if (SelectedType == 4)
            {
                medics.Add(new MedicBot(name, 100));
            }
            else if (SelectedType == 5)
            {
                chefs.Add(new ChefBot(name, 100));
            }
            else if (SelectedType == 6)
            {
                deliveries.Add(new DeliveryBot(name, 100));
            }
            RobotName = "";
            UpdateList();
        }

        private void RemoveRobot()
        {
            if (SelectedRobot is CleanerBot cleaner)
            {
                cleaners.Remove(cleaner);
            }
            else if (SelectedRobot is ExplorerBot explorer)
            {
                explorers.Remove(explorer);
            }
            else if (SelectedRobot is RepairBot repairer)
            {
                repairers.Remove(repairer);
            }
            else if (SelectedRobot is GuardBot guard)
            {
                guards.Remove(guard);
            }
            else if (SelectedRobot is MedicBot medic)
            {
                medics.Remove(medic);
            }
            else if (SelectedRobot is ChefBot chef)
            {
                chefs.Remove(chef);
            }
            else if (SelectedRobot is DeliveryBot delivery)
            {
                deliveries.Remove(delivery);
            }
            SelectedRobot = null;
            UpdateList();
        }

        private void CrazyAction()
        {
            if (SelectedRobot == null)
            {
                return;
            }

            int oldLogCount = Log.Count;
            string message = SelectedRobot.CrazyAction();

            if (Log.Count == oldLogCount)
            {
                Log.Add(message);
            }
            UpdateList();
        }

        private void Charge()
        {
            if (SelectedRobot is IChargeable robot)
            {
                Log.Add(robot.Charge());
            }

            UpdateList();
        }

        private void Scan()
        {
            if (SelectedRobot is IScan robot)
            {
                Log.Add(robot.Scan());
            }

            UpdateList();
        }

        private RepairBot? FindRepairBot()
        {
            return repairers.GetAll()
                .FirstOrDefault(r => r != SelectedRobot);
        }

        private void Repair()
        {
            RepairBot? mechanic = FindRepairBot();

            if (mechanic != null && SelectedRobot != null)
            {
                Log.Add(mechanic.Repair(SelectedRobot));
            }

            UpdateList();
        }

        private void UpdateCommands()
        {
            AddCommand.RaiseCanExecuteChanged();
            RemoveCommand.RaiseCanExecuteChanged();
            CrazyCommand.RaiseCanExecuteChanged();
            ChargeCommand.RaiseCanExecuteChanged();
            ScanCommand.RaiseCanExecuteChanged();
            RepairCommand.RaiseCanExecuteChanged();
        }

        private void Notify(string property)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(property));
        }
    }
}