using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyUraniumDemo.Models
{
    public partial class Player : ObservableObject
    {
        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private int score;
    }
}
