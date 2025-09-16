using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace orai2.ViewModel
{
    internal class MenuViewModel : ViewModelBase
    {
        public bool Easy { get; private set; }
        public bool Medium { get; private set; }
        public bool Hard { get; private set; }

        public RelayCommand<string> SwitchDiffCommand { get; private set; }

        public RelayCommand ExitCommand { get; private set; }

        public event EventHandler ExitEvent;

        public MenuViewModel()
        {
            Easy = true;
            Medium = false;
            Hard = true;
            SwitchDiffCommand = new RelayCommand<string>(SwitchDiff);
            ExitCommand = new RelayCommand(OnExit);
        }


        public MenuViewModel(bool easy, bool medium, bool hard) : this()
        {
            Easy = easy;
            Medium = medium;
            Hard = hard;
        }

        private void SwitchDiff(string diff)
        {
            Easy = true;
            Medium = true;
            Hard = true;
            switch (diff)
            {
                case "1": Easy = false; UpdateView(); break;
                case "2": Medium = false; UpdateView(); break;
                case "3": Hard = false; UpdateView(); break;
                default: Medium = false; UpdateView(); break;
            }
        }

        private void UpdateView()
        {
            OnPropertyChanged(nameof(Easy));
            OnPropertyChanged(nameof(Medium));
            OnPropertyChanged(nameof(Hard));
        }

        private void OnExit()
        {
            ExitEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
