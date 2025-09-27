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
	public partial class Page1 : ContentPage
	{
		public Page1 ()
		{
            Title = "Cat";

            this.Opacity = 0;

            RelativeLayout layout = new RelativeLayout();

            Label catLabel = new Label
            {
                Text = "This is cat photo",
                FontSize = 28,
                TextColor = Color.Black
            };

            layout.Children.Add(catLabel,
                Constraint.RelativeToParent(p => p.Width * 0.5 - 100),
                Constraint.Constant(30)
            );

            Image catImage = new Image
            {
                Source = "cat.jpg",
                WidthRequest = 250,
                HeightRequest = 250
            };

            layout.Children.Add(catImage,
                Constraint.RelativeToView(catLabel, (p, v) => p.Width * 0.5 - 125),
                Constraint.RelativeToView(catLabel, (p, v) => v.Y + 50)
            );

            Button backButton = new Button
            {
                Text = "Back",
                WidthRequest = 100
            };

            layout.Children.Add(backButton,
                Constraint.RelativeToView(catImage, (p, v) => p.Width * 0.5 - 50),
                Constraint.RelativeToView(catImage, (p, v) => v.Y + v.Height + 30)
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