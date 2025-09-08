using System;
using System.Collections.ObjectModel;
using Client.Commands;
using Client.Services;
using Common.Dtos;

namespace Client.ViewModels
{
    public class MainViewModel
    {
        private readonly ObservatoryClient _client;

        public ObservableCollection<ObservatoryDto> Observatories { get; set; }

        public RelayCommand RefreshCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand AdvanceStateCommand { get; }
        public RelayCommand SearchCommand { get; }

        public string SearchQuery { get; set; }

        public MainViewModel()
        {
            _client = new ObservatoryClient();
            Observatories = new ObservableCollection<ObservatoryDto>();

            RefreshCommand = new RelayCommand(_ => LoadObservatories());
            DeleteCommand = new RelayCommand(id => DeleteObservatory((Guid)id));
            AdvanceStateCommand = new RelayCommand(id => AdvanceState((Guid)id));
            SearchCommand = new RelayCommand(_ => SearchObservatories());

            LoadObservatories();
        }

        private void LoadObservatories()
        {
            Observatories.Clear();
            foreach (var obs in _client.GetAll())
                Observatories.Add(obs);
        }

        private void DeleteObservatory(Guid id)
        {
            _client.Delete(id);
            LoadObservatories();
        }

        private void AdvanceState(Guid id)
        {
            _client.AdvanceState(id);
            LoadObservatories();
        }

        private void SearchObservatories()
        {
            Observatories.Clear();
            var result = _client.Search(SearchQuery ?? string.Empty);
            foreach (var obs in result)
                Observatories.Add(obs);
        }
    }
}
