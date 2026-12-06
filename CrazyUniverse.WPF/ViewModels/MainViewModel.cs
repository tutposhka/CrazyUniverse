using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using CrazyUniverse.Core;

namespace CrazyUniverse.WPF.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private Dictionary<string, Repository<Robot>> groups = CreateEmptyGroups();

        private readonly IWorldStorage dbStorage;
        private readonly JsonWorldStorage jsonStorage;
        private readonly XmlWorldStorage xmlStorage;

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
            IWorldStorage dbStorage,
            JsonWorldStorage jsonStorage,
            XmlWorldStorage xmlStorage)
        {
            this.dbStorage = dbStorage;
            this.jsonStorage = jsonStorage;
            this.xmlStorage = xmlStorage;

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

            groups["CleanerBot"].Add(new CleanerBot("Ash", 100));
            groups["ExplorerBot"].Add(new ExplorerBot("Pathfinder", 80));
            groups["RepairBot"].Add(new RepairBot("Marvin", 90));
            groups["GuardBot"].Add(new GuardBot("Revenant", 70));

            UpdateList();
            StatusMessage = "Active DB storage: " + dbStorage.GetType().Name;
        }

        private static Dictionary<string, Repository<Robot>> CreateEmptyGroups()
        {
            return new Dictionary<string, Repository<Robot>>
            {
                ["CleanerBot"] = new Repository<Robot>(),
                ["ExplorerBot"] = new Repository<Robot>(),
                ["RepairBot"] = new Repository<Robot>(),
                ["GuardBot"] = new Repository<Robot>(),
                ["MedicBot"] = new Repository<Robot>(),
                ["ChefBot"] = new Repository<Robot>(),
                ["DeliveryBot"] = new Repository<Robot>()
            };
        }

        private void HookLogs()
        {
            foreach (var pair in groups)
            {
                string tag = "[" + pair.Key.Replace("Bot", "") + "] ";
                pair.Value.Log += text => Log.Add(tag + text);
            }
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
            if (SelectedType >= 0 && SelectedType < Types.Length)
            {
                return groups[Types[SelectedType]].GetAll();
            }

            return new List<Robot>();
        }

        public List<Robot> GetAllRobots()
        {
            return groups.Values.SelectMany(g => g.GetAll()).ToList();
        }

        private WorldDto CreateSnapshot()
        {
            WorldDto world = new WorldDto();

            foreach (var pair in groups)
            {
                string groupName = pair.Key + "s";
                foreach (Robot r in pair.Value.GetAll())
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

            return world;
        }

        private void RestoreFromDto(WorldDto world)
        {
            Dictionary<string, Repository<Robot>> restored = CreateEmptyGroups();

            foreach (RobotDto dto in world.Robots)
            {
                Robot robot = RobotFactory.CreateFromDto(dto);
                if (!restored.ContainsKey(dto.Type))
                {
                    throw new InvalidDataException("Unknown robot group: " + dto.Type);
                }

                restored[dto.Type].Add(robot);
            }

            groups = restored;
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
                await dbStorage.SaveAsync(snapshot, "");
                StatusMessage = "Saved via " + dbStorage.GetType().Name;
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
                WorldDto loaded = await dbStorage.LoadAsync("");
                RestoreFromDto(loaded);
                StatusMessage = "Loaded via " + dbStorage.GetType().Name;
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

            var typeGroups = GetAllRobots()
                .GroupBy(r => r.GetType().Name);

            Stats = "";
            foreach (var group in typeGroups)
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
            try
            {
                string type = Types[SelectedType];
                string name = RobotName.Trim();
                Robot robot = RobotFactory.CreateNew(type, name, 100);
                groups[type].Add(robot);

                RobotName = "";
                StatusMessage = "Added " + robot.Name;
                UpdateList();
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        private void RemoveRobot()
        {
            if (SelectedRobot == null)
            {
                return;
            }

            string type = SelectedRobot.GetType().Name;
            if (groups.ContainsKey(type))
            {
                groups[type].Remove(SelectedRobot);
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
            return groups["RepairBot"]
                .GetAll()
                .OfType<RepairBot>()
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