using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Fantasy_science.Models;

namespace Fantasy_science
{
    public partial class MainWindow : Window
    {
        private int IdOffice;
        private string PostName;
        private string FullName;

        private ObservableCollection<Equipment> _allEquipment = new ObservableCollection<Equipment>();
        private ICollectionView _collectionView;

        public MainWindow(string postName, int idOffice, string fullName)
        {
            InitializeComponent();
            PostName = postName;
            IdOffice = idOffice;
            FullName = fullName;

            UserFullNameLabel.Text = FullName;

            if (PostName == "администратор бд" || PostName == "заведующий лабораторией" || PostName == "заведующий складом")
            {
                BtnAddEquipment.Visibility = Visibility.Visible;
            }
            else
            {
                BtnAddEquipment.Visibility = Visibility.Collapsed;
            }

            // Настройка видимости элементов управления в зависимости от роли
            if (PostName == "администратор бд" || PostName == "инженер")
            {
                SearchBlock.Visibility = Visibility.Visible;
                OfficeBlock.Visibility = Visibility.Visible;
                SortBlock.Visibility = Visibility.Visible;
            }
            else
            {
                SearchBlock.Visibility = Visibility.Collapsed;
                OfficeBlock.Visibility = Visibility.Collapsed;
                SortBlock.Visibility = Visibility.Collapsed;
            }

            LvEquipment.ItemsSource = _allEquipment;
            _collectionView = CollectionViewSource.GetDefaultView(_allEquipment);
            _collectionView.Filter = FilterEquipment;

            LoadData();
            LoadFilters();
        }

        // Инициализация списков для фильтрации и сортировки
        private void LoadFilters()
        {
            CmbSort.Items.Add("Без сортировки");
            CmbSort.Items.Add("По весу (возрастание)");
            CmbSort.Items.Add("По весу (убывание)");
            CmbSort.SelectedIndex = 0;

            using (var db = new FantasyScienceContext())
            {
                var offices = db.Offices.ToList();
                var filterList = new List<Office> { new Office { IdOffice = -1, FullName = "Все подразделения" } };
                filterList.AddRange(offices);

                CmbFilter.ItemsSource = filterList;
                CmbFilter.DisplayMemberPath = "FullName";
                CmbFilter.SelectedValuePath = "IdOffice";
                CmbFilter.SelectedIndex = 0;
            }
        }

        private BitmapImage LoadImageFromBytes(string fileName)
        {
            try
            {
                string fullPath;
                // Проверка на заглушки или отсутствие фото
                if (string.IsNullOrEmpty(fileName) || fileName == "утеряно, в новую систему сделаем новое" || fileName == "засекречено")
                {
                    fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "stub.jpg");
                }
                else
                {
                    fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", fileName);
                }

                if (!File.Exists(fullPath))
                {
                    fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "stub.jpg");
                }

                var image = new BitmapImage();
                using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.StreamSource = stream;
                    image.EndInit();
                }
                image.Freeze(); // Делаем объект неизменяемым для потокобезопасности и производительности
                return image;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки изображения: {ex.Message}");
                string stubPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "stub.jpg");
                if (File.Exists(stubPath))
                {
                    var image = new BitmapImage();
                    using (var stream = new FileStream(stubPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.StreamSource = stream;
                        image.EndInit();
                    }
                    image.Freeze();
                    return image;
                }
                return null;
            }
        }

        private void LoadData()
        {
            try
            {
                using (var db = new FantasyScienceContext())
                {
                    var query = db.Equipment.AsQueryable();

                    if (PostName != "администратор бд" && PostName != "инженер" && PostName != "гость")
                    {
                        query = query.Where(e => e.IdAuditoriumNavigation.IdOffice == IdOffice);
                    }

                    var rawList = query.Select(e => new
                    {
                        e.IdEquipment,
                        e.NameEquipment,
                        e.InventoryNumber,
                        e.BalanceDate,
                        e.ServiceLife,
                        Descriptoin = e.Descriptoin ?? string.Empty,
                        e.Photo,
                        e.Weight,
                        NameAuditorium = e.IdAuditoriumNavigation.AuditoriumName,
                        OfficeFullName = e.IdAuditoriumNavigation.IdOfficeNavigation.FullName,
                        IdOffice = e.IdAuditoriumNavigation.IdOffice
                    }).ToList();
                    _allEquipment.Clear();

                    foreach (var item in rawList)
                    {
                        var viewItem = new Equipment
                        {
                            IdEquipment = item.IdEquipment,
                            NameEquipment = item.NameEquipment ?? string.Empty,
                            InventoryNumber = item.InventoryNumber ?? string.Empty,
                            Description = item.Descriptoin ?? string.Empty,
                            AuditoriumName = item.NameAuditorium ?? string.Empty,
                            IsAuditoriumVisible = !string.IsNullOrEmpty(item.NameAuditorium),
                            OfficeFullName = item.OfficeFullName ?? string.Empty,
                            IsOfficeVisible = !string.IsNullOrEmpty(item.OfficeFullName),
                            Weight = item.Weight,
                            IdOffice = item.IdOffice
                        };

                        viewItem.ImageSource = LoadImageFromBytes(item.Photo);
                        if (string.IsNullOrEmpty(item.Photo) ||
                            item.Photo == "утеряно, в новую систему сделаем новое" ||
                            item.Photo == "засекречено")
                        {
                            viewItem.Photo = "/Resources/stub.jpg";
                        }
                        else
                        {
                            viewItem.Photo = $"/Resources/{item.Photo}";
                        }

                        if (PostName == "администратор бд" ||
                            PostName == "заведующий лабораторией" ||
                            PostName == "заведующий складом")
                        {
                            viewItem.StatusVisibility = Visibility.Visible;

                            if (item.BalanceDate != default)
                            {
                                int endYear = item.BalanceDate.Year + item.ServiceLife;
                                int currentYear = DateTime.Now.Year;

                                if (endYear < currentYear)
                                {
                                    viewItem.StatusText = "На списание";
                                    viewItem.StatusColor = (SolidColorBrush)Application.Current.Resources["ErrorBrush"];
                                }
                                else if (endYear == currentYear)
                                {
                                    viewItem.StatusText = "Срок службы истекает в этом году";
                                    viewItem.StatusColor = (SolidColorBrush)Application.Current.Resources["SecondaryBrush"];
                                }
                                else
                                {
                                    viewItem.StatusText = $"Срок службы до: {endYear}";
                                    viewItem.StatusColor = Brushes.Transparent;
                                }
                            }
                            else
                            {
                                viewItem.StatusText = "Дата постановки не указана";
                                viewItem.StatusColor = Brushes.Transparent;
                            }
                        }
                        else
                        {
                            viewItem.StatusVisibility = Visibility.Collapsed;
                        }

                        _allEquipment.Add(viewItem);
                    }
                }
                _collectionView?.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool FilterEquipment(object obj)
        {
            if (obj is not Equipment equipment)
                return false;

            string searchText = TxtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                bool matchesSearch =
                    (equipment.NameEquipment != null && equipment.NameEquipment.ToLower().Contains(searchText)) ||
                    (equipment.Description != null && equipment.Description.ToLower().Contains(searchText)) ||
                    (equipment.InventoryNumber != null && equipment.InventoryNumber.ToLower().Contains(searchText));

                if (!matchesSearch)
                    return false;
            }

            if (CmbFilter.SelectedValue != null && (int)CmbFilter.SelectedValue != -1)
            {
                int selectedOfficeId = (int)CmbFilter.SelectedValue;
                if (equipment.IdOffice != selectedOfficeId)
                    return false;
            }

            return true;
        }

        private void ApplySorting()
        {
            if (_collectionView == null) return;

            using (_collectionView.DeferRefresh())
            {
                _collectionView.SortDescriptions.Clear();

                switch (CmbSort.SelectedIndex)
                {
                    case 1: //возрастание
                        _collectionView.SortDescriptions.Add(new SortDescription("Weight", ListSortDirection.Ascending));
                        break;
                    case 2: //убывание
                        _collectionView.SortDescriptions.Add(new SortDescription("Weight", ListSortDirection.Descending));
                        break;
                    default:
                        // Без сортировки
                        break;
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _collectionView?.Refresh();
        }

        private void CmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _collectionView?.Refresh();
        }

        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplySorting();
        }

        private void BtnAddEquipment_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditWindow(null, PostName, IdOffice);
            if (addWindow.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void LvEquipment_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Проверяем, может ли пользователь смотерть подробную информацию
            if (PostName != "лаборант" && PostName != "гость" && PostName != "менеджер по персоналу")
            {
                if (LvEquipment.SelectedItem is Equipment selectedItem && selectedItem.IdEquipment.HasValue)
                {
                    var editWindow = new AddEditWindow(selectedItem.IdEquipment.Value, PostName, IdOffice);
                    if (editWindow.ShowDialog() == true)
                    {
                        LoadData();
                    }
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        LvEquipment.SelectedItem = null;
                    }), System.Windows.Threading.DispatcherPriority.Background);
                }
            }
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }

    public class Equipment : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public string NameEquipment { get; set; }
        public string AuditoriumName { get; set; }
        public string OfficeFullName { get; set; }
        public string? Photo { get; set; }
        public string Description { get; set; }
        public bool IsAuditoriumVisible { get; set; }
        public bool IsOfficeVisible { get; set; }
        public string StatusText { get; set; }
        public Brush StatusColor { get; set; }
        public Visibility StatusVisibility { get; set; }
        public ImageSource ImageSource { get; set; }
        public int? IdEquipment { get; set; }
        public string InventoryNumber { get; set; }
        public int? IdOffice { get; set; }
        public int Weight { get; set; }
        public Visibility RoomVisibility { get; set; }
        public void Refresh()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(""));
        }
    }
}