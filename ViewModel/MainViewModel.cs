using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using QueryTask.Context;
using QueryTask.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;


namespace QueryTask.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly AppDbContext _ctx;
        private ObservableCollection<Book> _items = new();
        private Book? _selectedItem;
        private string _field1;
        private string _field2;

        public MainViewModel()
        {
            _ctx = new AppDbContext();
            AddCommand = new RelayCommand(_ => AddBook(), _ => CanAddOrUpdate());
            UpdateCommand = new RelayCommand(_ => UpdateBook(), _ => SelectedItem != null && CanAddOrUpdate());
            DeleteCommand = new RelayCommand(_ => DeleteBook(), _ => SelectedItem != null);
            InitializeDatabase();
        }
        public ObservableCollection<Book> Items
        {
            get => _items;
            set
            {
                _items = value;
                OnPropertyChanged();
            }
        }

        public Book? SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged();
                if (_selectedItem != null)
                {
                    Field1 = _selectedItem.Title;
                    Field2 = _selectedItem.Author;
                }
                else
                {
                    ClearFields();
                }
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string Field1
        {
            get => _field1;
            set
            {
                _field1 = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string Field2
        {
            get => _field2;
            set
            {
                _field2 = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }

        private void InitializeDatabase()
        {
            _ctx.Database.EnsureCreated();
            LoadBooks();
        }

        private void LoadBooks()
        {
            _ctx.Books.Load();
            Items = new ObservableCollection<Book>(_ctx.Books.Local.ToObservableCollection());
        }

        private bool CanAddOrUpdate()
        {
            return !string.IsNullOrWhiteSpace(Field1) && !string.IsNullOrWhiteSpace(Field2);
        }

        private void AddBook()
        {
            var newBook = new Book
            {
                Title = Field1.Trim(),
                Author = Field2.Trim()
            };
            _ctx.Books.Add(newBook);
            _ctx.SaveChanges();
            Items.Add(newBook);
            ClearFields();
        }

        private void UpdateBook()
        {
            if (SelectedItem == null) return;
            SelectedItem.Title = Field1.Trim();
            SelectedItem.Author = Field2.Trim();
            _ctx.Books.Update(SelectedItem);
            _ctx.SaveChanges();
            var index = Items.IndexOf(SelectedItem);
            if (index >= 0)
            {
                Items[index] = SelectedItem;
            }
            ClearFields();
            SelectedItem = null;
        }

        private void DeleteBook()
        {
            if (SelectedItem == null) return;
            _ctx.Books.Remove(SelectedItem);
            _ctx.SaveChanges();
            Items.Remove(SelectedItem);
            ClearFields();
        }

        private void ClearFields()
        {
            Field1 = string.Empty;
            Field2 = string.Empty;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
