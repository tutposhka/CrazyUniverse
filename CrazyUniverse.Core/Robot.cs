using System.ComponentModel;

namespace CrazyUniverse.Core
{
    public abstract class Robot : INotifyPropertyChanged
    {
        public Guid Id { get; }
        public string Name { get; }
        public RobotStatus Status { get; private set; }

        public int Battery => Status.Battery;
        public int Reactions => Status.Reactions;

        public string Info => GetInfo();

        internal bool InRepository { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public event Action<Robot, string>? ActionDone;
        public event Action<string>? ReactionDone;

        protected Robot(string name, int battery)
            : this(Guid.NewGuid(), name, battery, 0)
        {
        }

        protected Robot(Guid id, string name, int battery, int reactions)
        {
            if (id == Guid.Empty)
            {
                id = Guid.NewGuid();
            }

            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 30)
            {
                throw new ArgumentException("Name must be 1-30 characters");
            }

            Id = id;
            Name = name.Trim();
            Status = RobotStatus.Create(battery, reactions);
        }

        public void UseBattery(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Amount cannot be negative");
            }

            int nextBattery = Math.Max(0, Battery - amount);
            Status = Status with { Battery = nextBattery };

            Notify(nameof(Status));
            Notify(nameof(Battery));
            Notify(nameof(Info));
        }

        public void AddBattery(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Amount cannot be negative");
            }

            int nextBattery = Math.Min(100, Battery + amount);
            Status = Status with { Battery = nextBattery };

            Notify(nameof(Status));
            Notify(nameof(Battery));
            Notify(nameof(Info));
        }

        public virtual string GetInfo()
        {
            return Name + " [" + Id.ToString().Substring(0, 8) + "] | Battery: " + Battery
                + "% | Reactions: " + Reactions;
        }

        protected string FinishAction(string message)
        {
            ActionDone?.Invoke(this, message);
            return message;
        }

        internal void OnRepositoryEvent(object? sender, RobotEventArgs e)
        {
            if (e.Actor == this)
            {
                return;
            }

            Status = Status with { Reactions = Reactions + 1 };

            string message;

            if (e.Type == RobotEventType.Added)
            {
                message = Name + " welcomes " + e.Actor.Name;
            }
            else if (e.Type == RobotEventType.Removed)
            {
                message = Name + " says bye to " + e.Actor.Name;
            }
            else
            {
                UseBattery(1);
                message = ReactToAction(e.Actor) + " (-1 battery)";
            }

            Notify(nameof(Status));
            Notify(nameof(Reactions));
            Notify(nameof(Info));

            ReactionDone?.Invoke(message);
        }

        protected virtual string ReactToAction(Robot other)
        {
            return Name + " watches " + other.Name;
        }

        private void Notify(string property)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(property));
        }

        public abstract string CrazyAction();
    }
}