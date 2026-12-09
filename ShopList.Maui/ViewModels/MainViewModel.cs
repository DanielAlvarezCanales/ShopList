using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;
using ShopList.Maui.Views;
using System.Collections.ObjectModel;

namespace ShopList.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
      
        [ObservableProperty]
        private ObservableCollection<ShopListItem> _items;

        public MainViewModel()
        {
            //Items = new ObservableCollection<ShopListItem>();
            //LoadData();
            LoadItemsAsync();
        }
        //public void LoadData()
        //{
        //    Items.Add(   new ShopListItem {Nombre = "Leche",Cantidad = 2, Comprado = false}  );

        //    Items.Add
        //        (new ShopListItem
        //        {
        //            Nombre = "pan",
        //            Cantidad = 14,
        //            Comprado = true
        //        }
        //        );

        //    Items.Add
        //        (new ShopListItem
        //        {
        //            Nombre = "Mantequilla",
        //            Cantidad = 1,
        //            Comprado = false
        //        }
        //        );


        //}

        private async Task LoadItemsAsync()
        {
            var allItems = await AppSqliteDataBase.GetAllAsync();
            Items = new ObservableCollection<ShopListItem>(allItems);
        }

        [RelayCommand]
        private async Task ShowItemDetailFormAsync(ShopListItem item)
        {
            await Shell.Current.GoToAsync(
                nameof(ItemDetailPage),
                parameters: new Dictionary<string, object>
                {
                    { "Item", item} 
                });
        }

        [RelayCommand]
        private async Task ShowNewFormAsync()
        {
            await Shell.Current.GoToAsync(
                nameof(EditItemPage), parameters: new Dictionary<string, object>
                {
                    {"Item", new ShopListItem() },
                    {"RefreshParentAction", RefreshAddedAction }
                });
        }

        [RelayCommand]
        private async Task DeleteItem(ShopListItem item)
        {
            //Eliminar el articulo de la base de datos
            await AppSqliteDataBase.DeleteAsync(item);
            //Eliminar el articulo del observableCollection
            Items.Remove(item);
        }

        protected async Task RefreshAddedAction(ShopListItem item)
        {
            Items.Add(item);
        }

    }

}
