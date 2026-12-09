using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;

namespace ShopList.Maui.ViewModels
{
    public partial class EditItemViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private ShopListItem _item;

        public Func<ShopListItem, Task> RefreshParentAction { get; set; }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out var item))
            {
                Item = (ShopListItem)item;
            }
            if(query.TryGetValue("RefreshParentAction", out var refreshParentAction))
            {
                RefreshParentAction = (Func<ShopListItem, Task>)refreshParentAction;
            }
            query.Clear();
        }



        [RelayCommand]
        public async Task SaveAsync()
        {
            //Guardar el nuevo articulo en la base de datos de la lista de compras
            await AppSqliteDataBase.AddAsync(Item);
            //Agregar el nuevo articulo en el observableCollection
            await RefreshParentAction(Item);
            //Regresamos a la pagina padre            
            await Shell.Current.GoToAsync("..");
        }
    }
}
