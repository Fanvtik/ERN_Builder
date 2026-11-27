using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.DTO.Sign
{
	public partial class SignEditDTO:ObservableObject
	{
		[ObservableProperty]
		private int id;

		[ObservableProperty]
		private string name = "";

		[ObservableProperty]
		private string description = "";

		[ObservableProperty]
		private string fullNumber = "";

        [ObservableProperty]
		private int categoryId;
		[ObservableProperty]
		private string selectedImagePath="";

        [ObservableProperty]
        private string? numberError;

        [ObservableProperty]
        private string? nameError;

        [ObservableProperty]
        private string? categoryError;
    }
}
