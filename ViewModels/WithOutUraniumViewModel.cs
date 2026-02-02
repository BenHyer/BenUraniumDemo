using MyUraniumDemo.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Microsoft.Maui.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MyUraniumDemo.ViewModels
{
    public partial class WithOutUraniumViewModel : ObservableObject
    {
        [ObservableProperty]
        public ObservableCollection<Player> players;

        [ObservableProperty]
        private string? playerNameInput;

        [RelayCommand]
        private void AddPlayer()
        {
            if (!string.IsNullOrWhiteSpace(PlayerNameInput))
            {
                Players.Add(new Player
                {
                    Name = PlayerNameInput,
                    Score = 0
                });
                PlayerNameInput = string.Empty;
            }
        }

        public WithOutUraniumViewModel()
        {
            Players = new ObservableCollection<Player>();
            PopulatePlayers();
        }

        private void PopulatePlayers()
        {
            var random = new Random();
            var names = new[] { "Alice", "Bob", "Charlie", "Diana", "Eve", "Frank", "Grace", "Henry", "Ivy", "Jack" };

            for (int i = 0; i < 10; i++)
            {
                Players.Add(new Player
                {
                    Name = names[i],
                    Score = random.Next(0, 1001)
                });
            }
        }
    }
}
