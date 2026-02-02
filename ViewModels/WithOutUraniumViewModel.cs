using MyUraniumDemo.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MyUraniumDemo.ViewModels
{
    public partial class WithOutUraniumViewModel
    {
        
        public ObservableCollection<Player> Players { get; set; }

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
