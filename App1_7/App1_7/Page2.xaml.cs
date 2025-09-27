using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace App1_7
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class Page2 : ContentPage
	{
		public Page2 ()
		{
            Title = "Dog";

            this.Opacity = 0;

            RelativeLayout layout = new RelativeLayout();

            Label dogLabel = new Label
            {
                Text = "This is dog photo",
                FontSize = 28,
                TextColor = Color.Black
            };

            layout.Children.Add(dogLabel,
                Constraint.RelativeToParent(p => p.Width * 0.5 - 100),
                Constraint.Constant(30)
            );

            Image dogImage = new Image
            {
                Source = "dog.jpg",
                WidthRequest = 250,
                HeightRequest = 250
            };

            layout.Children.Add(dogImage,
                Constraint.RelativeToView(dogLabel, (p, v) => p.Width * 0.5 - 125),
                Constraint.RelativeToView(dogLabel, (p, v) => v.Y + 50)
            );

            Button backButton = new Button
            {
                Text = "Back",
                WidthRequest = 100
            };

            layout.Children.Add(backButton,
                Constraint.RelativeToView(dogImage, (p, v) => p.Width * 0.5 - 50),
                Constraint.RelativeToView(dogImage, (p, v) => v.Y + v.Height + 30)
            );

            backButton.Clicked += BackButton_Click;

            Content = layout;

            //InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await this.FadeTo(1, 500);
        }

        private async void BackButton_Click(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}