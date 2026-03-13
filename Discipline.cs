using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DisciplineTracker
{
    public class Discipline : INotifyPropertyChanged
    {
        private string _name;
        private bool _status;

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public bool Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusColor));
                OnPropertyChanged(nameof(StatusValue));
            }
        }

        public string StatusColor => Status ? "Green" : "Red";
        public double StatusValue => Status ? 100 : 0;

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}