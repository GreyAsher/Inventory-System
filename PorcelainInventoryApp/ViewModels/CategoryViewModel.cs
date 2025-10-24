using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using AppService.Interfaces;
using Domain.Entities;
using MvvmHelpers;

namespace PorcelainInventoryApp.ViewModels
{
    public class CategoryViewModel : BaseViewModel
    {
        private readonly ICategoryService _categoryService;
        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged(nameof(SearchText));
                    CategoriesView.Refresh();
                }
            }
        }
        public ObservableCollection<Category> Categories { get; set; }
        public ICollectionView CategoriesView { get; }

        public ICommand RefreshCommand { get; }
        public ICommand EditCommand { get; }
        //public ICommand DeleteCommand { get; }

        public CategoryViewModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;
            Categories = new ObservableCollection<Category>();
            RefreshCommand = new RelayCommand(async () => await LoadCategories());
            CategoriesView = CollectionViewSource.GetDefaultView(Categories);
            CategoriesView.Filter = FilterCategories;
            //  EditCommand = new RelayCommand<Category>(async (category) => await EditCategory(category));
            //  DeleteCommand = new RelayCommand<Category>(async (category) => await DeleteCategory(category));

            _ = LoadCategories();
        }
        private bool FilterCategories(object obj)
        {
            if (obj is Category category)
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return true;
                return category.CategoryName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
            }
            return false;
        }
        public async Task LoadCategories()
        {
            try
            {
                Categories.Clear();
                var categoryList = await _categoryService.GetAllCategoriesAsync();
                foreach (var category in categoryList)
                {
                    Categories.Add(category);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading categories: " + ex.Message);
            }
        }

    /*    public async Task AddCategory(Category category)
        {
            if (category == null) return;

            try
            {
                await _categoryService.AddCategoryAsync(category);

                // Add new category to the ObservableCollection so UI updates immediately
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Categories.Add(category);
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding category: " + ex.Message);
            }
        }
*/

        private async Task EditCategory(Category category)
        {

            await _categoryService.UpdateCategoryAsync(category);
            await LoadCategories();
        }

        public async Task DeleteCategory(Category category)
        {
            if (category == null) return;

            try
            {
                await _categoryService.DeleteCategoryAsync(category.CategoryID);

                // Remove the category from the ObservableCollection so UI updates immediately
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Categories.Remove(category);
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting category: " + ex.Message);
            }
        }
    }
}



