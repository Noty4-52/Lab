using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Lab1.Properties;


namespace Lab1.Model
{
    public class Role : INotifyPropertyChanged
    {
        [AttributeUsage(AttributeTargets.Method)]
        internal sealed class NotifyPropertyChangedInvocatorAttribute : Attribute { }
        public int Id { get; set; }
        private string nameRole;
        /// <summary>
        /// наименование должности
        /// </summary>
        public string NameRole
        {
            get { return nameRole; }
            set
            {
                nameRole = value;
                OnPropertyChanged("NameRole");
            }
        }
        public Role() { }
        public Role(int id, string nameRole)
        {
            this.Id = id;
            this.NameRole = nameRole;
        }
        /// <summary>
        /// Метод поверхностного копирования
        /// </summary>
        /// <returns></returns>
        public Role ShallowCopy()
        {
            return (Role)this.MemberwiseClone();
        }
        public event PropertyChangedEventHandler PropertyChanged; 
            [NotifyPropertyChangedInvocator]
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }


    }
}
