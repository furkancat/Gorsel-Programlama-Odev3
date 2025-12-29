using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace FurkanCAT_23010310022_Odev3
{
    public class ToDoItem : INotifyPropertyChanged
    {
        string id, baslik, aciklama;
        bool tamamlandiMi;
        DateTime tarih;

        public event PropertyChangedEventHandler? PropertyChanged;

        void OnPropertyChanged([CallerMemberName] string propName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        public string Id
        {
            get
            {
                if (string.IsNullOrEmpty(id))
                    id = Guid.NewGuid().ToString();
                return id;
            }
            set => id = value;
        }

        public string Baslik
        {
            get => baslik;
            set
            {
                baslik = value;
                OnPropertyChanged();
            }
        }

        public string Aciklama
        {
            get => aciklama;
            set
            {
                aciklama = value;
                OnPropertyChanged();
            }
        }

        public bool TamamlandiMi
        {
            get => tamamlandiMi;
            set
            {
                tamamlandiMi = value;
                OnPropertyChanged();
            }
        }

        public DateTime Tarih
        {
            get => tarih;
            set
            {
                tarih = value;
                OnPropertyChanged();
            }
        }
    }
}
