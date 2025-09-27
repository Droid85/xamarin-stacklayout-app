using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace App1_7
{
    public partial class MainPage : ContentPage
    {
        private bool isNightTheme = false;
        private List<Label> labels = new List<Label>();
        public MainPage()
        {
            Title = "Pets";

            RelativeLayout relativeLayout = new RelativeLayout();

            Switch themeSwitch = new Switch
            {
                IsToggled = isNightTheme,
                HorizontalOptions = LayoutOptions.End
            };

            Label titleLabel = new Label
            {
                Text = "Pets",
                FontSize = 24,
                TextColor = Color.Black
            };

            labels.Add(titleLabel);

            relativeLayout.Children.Add(themeSwitch,
                Constraint.RelativeToParent(parent => parent.Width * 0.1 - 40),
                Constraint.Constant(20)
            );

            relativeLayout.Children.Add(titleLabel,
                Constraint.RelativeToParent(parent => parent.Width * 0.5 - 40),
                Constraint.Constant(20)
            );

            Image imageCat = new Image { Source = "cat.jpg" };
            Label catLabel = new Label { Text = "Cat", FontSize = 20, VerticalTextAlignment = TextAlignment.Center };
            Button catBtn = new Button { Text = "DETAILS" };
            catBtn.Clicked += ToPage1;
            labels.Add(catLabel);

            relativeLayout.Children.Add(imageCat,
                Constraint.Constant(20),
                Constraint.Constant(80),
                Constraint.Constant(80),
                Constraint.Constant(80)
            );

            relativeLayout.Children.Add(catLabel,
                Constraint.RelativeToView(imageCat, (p, v) => v.X + v.Width + 10),
                Constraint.RelativeToView(imageCat, (p, v) => v.Y + v.Height / 2 - 10)
            );

            relativeLayout.Children.Add(catBtn,
                Constraint.RelativeToView(catLabel, (p, v) => v.X + 200),
                Constraint.RelativeToView(imageCat, (p, v) => v.Y + v.Height / 2 - 15)
            );

            Image imageDog = new Image { Source = "dog.jpg" };
            Label dogLabel = new Label { Text = "Dog", FontSize = 20, VerticalTextAlignment = TextAlignment.Center };
            Button dogBtn = new Button { Text = "DETAILS" };
            dogBtn.Clicked += ToPage2;
            labels.Add(dogLabel);

            relativeLayout.Children.Add(imageDog,
                Constraint.Constant(20),
                Constraint.Constant(180),
                Constraint.Constant(80),
                Constraint.Constant(80)
            );
            relativeLayout.Children.Add(dogLabel,
                Constraint.RelativeToView(imageDog, (p, v) => v.X + v.Width + 10),
                Constraint.RelativeToView(imageDog, (p, v) => v.Y + v.Height / 2 - 10)
            );
            relativeLayout.Children.Add(dogBtn,
                Constraint.RelativeToView(dogLabel, (p, v) => v.X + 200),
                Constraint.RelativeToView(imageDog, (p, v) => v.Y + v.Height / 2 - 15)
            );

            Image imageShark = new Image { Source = "shark.jpg" };
            Label sharkLabel = new Label { Text = "Shark", FontSize = 20, VerticalTextAlignment = TextAlignment.Center };
            Button sharkBtn = new Button { Text = "DETAILS" };
            sharkBtn.Clicked += ToPage3;
            labels.Add(sharkLabel);

            relativeLayout.Children.Add(imageShark,
                Constraint.Constant(20),
                Constraint.Constant(280),
                Constraint.Constant(80),
                Constraint.Constant(80)
            );
            relativeLayout.Children.Add(sharkLabel,
                Constraint.RelativeToView(imageShark, (p, v) => v.X + v.Width + 10),
                Constraint.RelativeToView(imageShark, (p, v) => v.Y + v.Height / 2 - 10)
            );
            relativeLayout.Children.Add(sharkBtn,
                Constraint.RelativeToView(sharkLabel, (p, v) => v.X + 200),
                Constraint.RelativeToView(imageShark, (p, v) => v.Y + v.Height / 2 - 15)
            );

            UpdateBackgroundColor();

            themeSwitch.Toggled += (s, e) =>
            {
                isNightTheme = !isNightTheme;
                UpdateBackgroundColor();
            };

            Content = relativeLayout;
        }

        private void UpdateBackgroundColor()
        {
            this.BackgroundColor = isNightTheme
                ? (Color)Application.Current.Resources["BackgroundColorNightTheme"]
                : (Color)Application.Current.Resources["BackgroundColorWhiteTheme"];

            Color textColor = isNightTheme ? Color.White : Color.Black;
            foreach (var label in labels)
            {
                label.TextColor = textColor;
            }
        }

        private async void ToPage1(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Page1());
        }

        private async void ToPage2(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Page2());
        }

        private async void ToPage3(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Page3());
        }
    }
}
