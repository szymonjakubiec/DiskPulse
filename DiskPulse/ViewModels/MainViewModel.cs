using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiskPulse.Models;
using DiskPulse.Session;
using Microsoft.EntityFrameworkCore;

namespace DiskPulse.ViewModels
{
    internal partial class MainViewModel : ObservableObject
    {
        private List<StorageNode> storageNodeList = []; 

        public List<StorageNode> StorageNodeList
        {
            get => storageNodeList;
            set => SetProperty(ref storageNodeList, value);
        }

        public MainViewModel()
        {
            LoadStorageNodeList();
        }

        private void LoadStorageNodeList()
        {
            using MainDbContext dbContext = new();

            StorageNodeList = dbContext.StorageNodes
                .AsNoTracking()
                .ToList();
        }

        [RelayCommand]
        private void ExecuteAction(string? tag)
        {
            ExampleMessage = tag ?? string.Empty;
        }

        private string _exampleMessage = string.Empty;

        public string ExampleMessage
        {
            get => _exampleMessage;
            set => SetProperty(ref _exampleMessage, value);
        }
    }
}
