using System;
using MedesanDalianaLab7.Models;

namespace MedesanDalianaLab7
{
    public partial class ListPage : ContentPage
    {
        public ListPage()
        {
            InitializeComponent();
        }

        async void OnChooseButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ProductPage((ShopList)BindingContext)
            {
                BindingContext = new Product()
            });
        }

        private async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var shopList = (ShopList)BindingContext;
            await App.Database.SaveShopListAsync(shopList);
            await Navigation.PopAsync();
        }

        private async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            var shopList = (ShopList)BindingContext;
            await App.Database.DeleteShopListAsync(shopList);
            await Navigation.PopAsync();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            var shopList = (ShopList)BindingContext;
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopList.ID);
        }
    }
}
