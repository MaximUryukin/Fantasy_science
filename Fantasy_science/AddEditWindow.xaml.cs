using Microsoft.Win32;
using Fantasy_science.Models;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Fantasy_science
{
    public partial class AddEditWindow : Window
    {
        private readonly int? _equipmentId;
        private readonly string _postName;
        private readonly int _userOfficeId;

        private Models.Equipment _currentEquipment;
        private string _selectedImagePath;
        private bool _isImageChanged = false;

        public AddEditWindow(int? equipmentId, string postName, int userOfficeId)
        {
            InitializeComponent();
            _equipmentId = equipmentId;
            _postName = postName;
            _userOfficeId = userOfficeId;

            LoadDictionaries();
            InitForm();
        }

        private void LoadDictionaries()
        {
            try
            {
                using (var db = new FantasyScienceContext())
                {
                    var offices = db.Offices.ToList();
                    CmbOffice.ItemsSource = offices;
                    CmbOffice.DisplayMemberPath = "FullName";
                    CmbOffice.SelectedValuePath = "IdOffice";

                    var allRooms = db.Auditoria.ToList();
                    CmbRoom.ItemsSource = allRooms;
                    CmbRoom.DisplayMemberPath = "AuditoriumName";
                    CmbRoom.SelectedValuePath = "IdAuditorium";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void InitForm()
        {
            using (var db = new FantasyScienceContext())
            {
                if (_equipmentId.HasValue)
                {
                    _currentEquipment = db.Equipment.Find(_equipmentId.Value);

                    if (_currentEquipment == null)
                    {
                        MessageBox.Show("Оборудование не найдено!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        Close();
                        return;
                    }

                    if (_currentEquipment.IdAuditorium.HasValue)
                    {
                        db.Entry(_currentEquipment).Reference(e => e.IdAuditoriumNavigation).Load();
                        if (_currentEquipment.IdAuditoriumNavigation != null)
                            db.Entry(_currentEquipment.IdAuditoriumNavigation).Reference(a => a.IdOfficeNavigation).Load();
                    }

                    TxtTitle.Text = $"Редактирование: {_currentEquipment.NameEquipment}";
                    BtnAction.Content = "Сохранить изменения";

                    TxtName.Text = _currentEquipment.NameEquipment;
                    TxtInvNumber.Text = _currentEquipment.InventoryNumber;
                    TxtDescription.Text = _currentEquipment.Descriptoin;
                    TxtWeight.Text = _currentEquipment.Weight.ToString();
                    TxtYears.Text = _currentEquipment.ServiceLife.ToString();

                    if (_currentEquipment.BalanceDate != default)
                    {
                        DpDate.SelectedDate = _currentEquipment.BalanceDate.ToDateTime(new TimeOnly(0, 0));
                    }

                    int? officeToSelect = null;
                    if (_currentEquipment.IdAuditorium.HasValue)
                    {
                        var auditorium = db.Auditoria.Find(_currentEquipment.IdAuditorium.Value);
                        if (auditorium != null)
                            officeToSelect = auditorium.IdOffice;
                    }

                    if (officeToSelect.HasValue)
                    {
                        CmbOffice.SelectedValue = officeToSelect.Value;
                        FilterRoomsByOffice(officeToSelect.Value);

                        if (_currentEquipment.IdAuditorium.HasValue)
                        {
                            Dispatcher.BeginInvoke(new Action(() =>
                            {
                                CmbRoom.SelectedValue = _currentEquipment.IdAuditorium.Value;
                            }), System.Windows.Threading.DispatcherPriority.Background);
                        }
                    }
                    else
                    {
                        var allRooms = db.Auditoria.ToList();
                        CmbRoom.ItemsSource = allRooms;
                        CmbRoom.SelectedValue = _currentEquipment.IdAuditorium;
                    }

                    if (_postName == "заведующий лабораторией" || _postName == "заведующий складом")
                    {
                        CmbOffice.IsEnabled = false;
                    }

                    LoadImageSafe(_currentEquipment.Photo);

                    TxtInvNumber.IsReadOnly = true;
                    DpDate.IsEnabled = false;

                    bool isExpired = CheckIfExpired(_currentEquipment.BalanceDate, _currentEquipment.ServiceLife);
                    bool isOnStorage = !_currentEquipment.IdAuditorium.HasValue;

                    if (_postName == "администратор бд" && isOnStorage && isExpired)
                    {
                        BtnDelete.Visibility = Visibility.Visible;
                    }
                }
                else
                {
                    _currentEquipment = new Models.Equipment();
                    TxtTitle.Text = "Добавление оборудования";
                    BtnAction.Content = "Добавить";
                    DpDate.SelectedDate = DateTime.Now;
                    BtnDelete.Visibility = Visibility.Collapsed;

                    if (_postName == "заведующий лабораторией" || _postName == "заведующий складом")
                    {
                        CmbOffice.SelectedValue = _userOfficeId;
                        CmbOffice.IsEnabled = false;
                        FilterRoomsByOffice(_userOfficeId);
                    }
                }

                if (_postName != "администратор бд" && _postName != "заведующий лабораторией" && _postName != "заведующий складом")
                {
                    DisableEditing();
                }
            }
        }

        private void LoadImageSafe(string photoName)
        {
            string stubPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "stub.jpg");

            try
            {
                string fullPath = null;

                if (!string.IsNullOrEmpty(photoName) && photoName != "утеряно, в новую систему сделаем новое" && photoName != "засекречено")
                {
                    fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", photoName);
                }

                if (string.IsNullOrEmpty(fullPath) || !File.Exists(fullPath))
                {
                    fullPath = stubPath;
                }

                if (File.Exists(fullPath))
                {
                    var image = new BitmapImage();
                    using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.StreamSource = stream;
                        image.EndInit();
                    }
                    image.Freeze();
                    ImgPhoto.Source = image;
                }
                else
                {
                    ImgPhoto.Source = null;
                }
            }
            catch
            {
                try
                {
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
                        ImgPhoto.Source = image;
                    }
                    else
                        ImgPhoto.Source = null;
                }
                catch
                {
                    ImgPhoto.Source = null;
                }
            }
        }

        private void DisableEditing()
        {
            TxtName.IsReadOnly = true;
            TxtDescription.IsReadOnly = true;
            TxtWeight.IsReadOnly = true;
            TxtYears.IsReadOnly = true;
            CmbOffice.IsEnabled = false;
            CmbRoom.IsEnabled = false;
            BtnChangeImage.Visibility = Visibility.Collapsed;
            BtnAction.Visibility = Visibility.Collapsed;
            BtnDelete.Visibility = Visibility.Collapsed;
        }

        private bool CheckIfExpired(DateOnly dateTransfer, int years)
        {
            if (dateTransfer == default) return false;
            var endDate = dateTransfer.AddYears(years);
            return endDate < DateOnly.FromDateTime(DateTime.Now);
        }

        private void CmbOffice_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbOffice.SelectedValue != null && CmbOffice.SelectedValue is int officeId)
            {
                FilterRoomsByOffice(officeId);
                CmbRoom.SelectedValue = null;
            }
        }

        private void FilterRoomsByOffice(int officeId)
        {
            using (var db = new FantasyScienceContext())
            {
                var rooms = db.Auditoria.Where(r => r.IdOffice == officeId).ToList();
                CmbRoom.ItemsSource = rooms;

                if (!rooms.Any())
                {
                    CmbRoom.ItemsSource = new List<Auditorium>();
                    CmbRoom.Text = "Нет аудиторий в этом подразделении";
                }
            }
        }

        private void BtnChangeImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            ofd.Title = "Выберите изображение";

            if (ofd.ShowDialog() == true)
            {
                try
                {
                    using (var stream = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.StreamSource = stream;
                        bitmap.DecodePixelWidth = 300;
                        bitmap.DecodePixelHeight = 200;
                        bitmap.EndInit();

                        if (bitmap.PixelWidth > 300 || bitmap.PixelHeight > 200)
                        {
                            MessageBox.Show($"Размер изображения не должен превышать 300x200 пикселей.\nТекущий размер: {bitmap.PixelWidth}x{bitmap.PixelHeight}",
                                "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }
                    _selectedImagePath = ofd.FileName;
                    var image = new BitmapImage();
                    using (var stream = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.DecodePixelWidth = 300;
                        image.DecodePixelHeight = 200;
                        image.StreamSource = stream;
                        image.EndInit();
                    }
                    image.Freeze();

                    ImgPhoto.Source = image;
                    _isImageChanged = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии изображения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtName.Text))
                    throw new Exception("Поле 'Наименование' не может быть пустым.");
                if (string.IsNullOrWhiteSpace(TxtInvNumber.Text))
                    throw new Exception("Поле 'Инвентарный номер' не может быть пустым.");

                if (!int.TryParse(TxtWeight.Text, out int weight))
                    throw new Exception("В поле 'Вес' введено некорректное значение.");
                if (weight <= 0)
                    throw new Exception("Поле 'Вес' должно быть больше нуля.");
                if (weight > 10000)
                    throw new Exception("Поле 'Вес' содержит слишком большое значение.");

                if (!int.TryParse(TxtYears.Text, out int years))
                    throw new Exception("В поле 'Срок службы' должно быть целое число.");
                if (years <= 0)
                    throw new Exception("Срок службы должен быть больше 0.");
                if (years > 100)
                    throw new Exception("Указан нереалистичный срок службы.");

                if (CmbOffice.SelectedValue == null)
                    throw new Exception("Выберите подразделение.");

                using (var db = new FantasyScienceContext())
                {
                    var existing = db.Equipment.FirstOrDefault(eq => eq.InventoryNumber == TxtInvNumber.Text);
                    if (existing != null && existing.IdEquipment != (_equipmentId ?? 0))
                    {
                        throw new Exception($"Оборудование с номером '{TxtInvNumber.Text}' уже существует.");
                    }

                    Models.Equipment equipmentToSave;
                    if (_equipmentId.HasValue)
                    {
                        equipmentToSave = db.Equipment.Find(_equipmentId.Value);
                        if (equipmentToSave == null)
                            throw new Exception("Оборудование не найдено в базе данных.");
                    }
                    else
                    {
                        equipmentToSave = new Models.Equipment();
                        int maxId = db.Equipment.Any() ? db.Equipment.Max(eq => eq.IdEquipment) : 0;
                        equipmentToSave.IdEquipment = maxId + 1;
                        db.Equipment.Add(equipmentToSave);
                    }

                    equipmentToSave.NameEquipment = TxtName.Text;
                    equipmentToSave.Descriptoin = TxtDescription.Text;
                    equipmentToSave.InventoryNumber = TxtInvNumber.Text;
                    equipmentToSave.Weight = weight;
                    equipmentToSave.ServiceLife = years;

                    int? selectedRoomId = null;
                    if (CmbRoom.SelectedValue != null)
                    {
                        if (CmbRoom.SelectedValue is int roomId)
                            selectedRoomId = roomId;
                        else if (CmbRoom.SelectedValue is string roomIdStr && int.TryParse(roomIdStr, out int parsedId))
                            selectedRoomId = parsedId;
                    }
                    equipmentToSave.IdAuditorium = selectedRoomId;

                    if (DpDate.SelectedDate.HasValue)
                    {
                        equipmentToSave.BalanceDate = DateOnly.FromDateTime(DpDate.SelectedDate.Value);
                    }
                    else if (!_equipmentId.HasValue)
                    {
                        equipmentToSave.BalanceDate = DateOnly.FromDateTime(DateTime.Now);
                    }

                    string oldPhotoName = equipmentToSave.Photo;

                    if (_isImageChanged && !string.IsNullOrEmpty(_selectedImagePath))
                    {
                        string resourcesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
                        if (!Directory.Exists(resourcesPath))
                            Directory.CreateDirectory(resourcesPath);

                        // Генерируем уникальное имя файла на основе оригинального
                        string originalFileName = Path.GetFileName(_selectedImagePath);
                        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
                        string extension = Path.GetExtension(originalFileName);

                        // Добавляем timestamp для уникальности
                        string newFileName = $"{fileNameWithoutExt}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
                        string destPath = Path.Combine(resourcesPath, newFileName);
                        File.Copy(_selectedImagePath, destPath, true);
                        equipmentToSave.Photo = newFileName;

                        // Удаляем старое фото, если оно существует и не является заглушкой
                        if (!string.IsNullOrEmpty(oldPhotoName) &&
                            oldPhotoName != "утеряно, в новую систему сделаем новое" &&
                            oldPhotoName != "засекречено")
                        {
                            string oldPath = Path.Combine(resourcesPath, oldPhotoName);
                            if (File.Exists(oldPath))
                            {
                                try
                                {
                                    File.Delete(oldPath);
                                }
                                catch (Exception ex)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Не удалось удалить старое фото: {ex.Message}");
                                }
                            }
                        }
                    }

                    db.SaveChanges();
                    ImgPhoto.Source = null;
                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                    MessageBox.Show("Данные успешно сохранены!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите удалить это оборудование?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new FantasyScienceContext())
                    {
                        var eq = db.Equipment.Find(_equipmentId);
                        if (eq != null)
                        {
                            string photoToDelete = eq.Photo;

                            ImgPhoto.Source = null;

                            db.Equipment.Remove(eq);
                            db.SaveChanges();

                            GC.Collect();
                            GC.WaitForPendingFinalizers();

                            if (!string.IsNullOrEmpty(photoToDelete) &&
                                photoToDelete != "утеряно, в новую систему сделаем новое" &&
                                photoToDelete != "засекречено")
                            {
                                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", photoToDelete);
                                if (File.Exists(path))
                                {
                                    try { File.Delete(path); } catch { }
                                }
                            }

                            MessageBox.Show("Оборудование успешно удалено!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                            DialogResult = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}