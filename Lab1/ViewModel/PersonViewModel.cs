using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab1.Model;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Lab1.Helper;
using Lab1.View;
using System.Reflection;
using System.Windows;

namespace Lab1.ViewModel
{
    internal sealed class NotifyPropertyChangedInvocatorAttribute : Attribute { }
    public class PersonViewModel : INotifyPropertyChanged
    {
        private PersonDPO selectedPersonDPO;
        public PersonDPO SelectedPersonDPO
        {
            get { return selectedPersonDPO; }
            set
            {
                selectedPersonDPO = value;
                OnPropertyChanged("SelectedPersonDPO");
            }
        }
        public ObservableCollection<Person> ListPerson { get; set; } = new ObservableCollection<Person>();
        public ObservableCollection<PersonDPO> ListPersonDPO{ get; set; } = new ObservableCollection<PersonDPO>();
        public PersonViewModel()
        { 
            this.ListPerson.Add(
                new Person
                {
                    Id = 1,
                    RoleId = 1,
                    FirstName = "Ivan",
                    LastName = "Ivanov",
                    Birthday = new DateTime(1980, 02, 28)
                });
            this.ListPerson.Add(
                new Person
                {
                    Id = 2,
                    RoleId = 2,
                    FirstName = "Petr",
                    LastName = "Petrov",
                    Birthday = new DateTime(1981, 03, 20)
                });
            this.ListPerson.Add(
                new Person
                {
                    Id = 3,
                    RoleId = 3,
                    FirstName = "Victor",
                    LastName = "Victorov",
                    Birthday = new DateTime(1983, 05, 10)
                });
            this.ListPerson.Add(
                new Person
                {
                    Id = 4,
                    RoleId = 3,
                    FirstName = "Cidor",
                    LastName = "Cidorov",
                    Birthday = new DateTime(1982, 04, 15)
                });
            ListPersonDPO = GetListPersonDPO();
        }
        public ObservableCollection<PersonDPO> GetListPersonDPO()
        {
            foreach (var person in ListPerson)
            {
                PersonDPO p = new PersonDPO();
                p = p.CopyFromPerson(person);
                ListPersonDPO.Add(p);
            }
            return ListPersonDPO;
        }
        public int MaxId()
        {
            int max = 0;
            foreach (var r in this.ListPerson)
            {
                if (max < r.Id)
                {
                    max = r.Id;
                };
            }
            return max;
        }
        #region AddPerson
        private RelayCommand addPerson;
        public RelayCommand AddPerson
        {
            get
            {
                return addPerson ??
                    (addPerson = new RelayCommand (obj =>
                    {
                        WindowNewEmployee wnPerson = new WindowNewEmployee
                        {
                            Title = "Новый сотрудник"
                        };
                        int maxIdPerson = MaxId() + 1;
                        PersonDPO per = new PersonDPO
                        {
                            Id = maxIdPerson,
                            Birthday = DateTime.Now
                        };
                        wnPerson.DataContext = per;
                        if (wnPerson.ShowDialog() == true)
                        {
                            Role r = (Role)wnPerson.CbRole.SelectedValue;
                            per.RoleName = r.NameRole;
                            ListPersonDPO.Add(per);
                            Person p = new Person();
                            p = p.CopyFromPersonDPO(per);
                            ListPerson.Add(p);
                        }
                    },
                    (obj) => true));
            }
        }
        private RelayCommand editPerson;
        public RelayCommand EditPerson
        {
            get
            {
                return editPerson ??
                (editPerson = new RelayCommand(obj =>
                {
                    WindowNewEmployee wnPerson = new WindowNewEmployee()
                    {
                        Title = "Редактирование данных сотрудника",
                    };
                    PersonDPO personDPO = SelectedPersonDPO;
                    PersonDPO tempPerson = new PersonDPO();
                    tempPerson = personDPO.ShallowCopy();
                    wnPerson.DataContext = tempPerson;
                    //wnPerson.CbRole.ItemsSource = new ListRole();
                    if (wnPerson.ShowDialog() == true)
                    {
                        // сохранение данных в оперативной памяти
                        // перенос данных из временного класса в класс отображения
                        // данных
                        Role r = (Role)wnPerson.CbRole.SelectedValue;
                        personDPO.RoleName = r.NameRole;
                        personDPO.FirstName = tempPerson.FirstName;
                        personDPO.LastName = tempPerson.LastName;
                        personDPO.Birthday = tempPerson.Birthday;
                        // перенос данных из класса отображения данных в класс Person
                        FindPerson finder = new FindPerson(personDPO.Id);
                        List<Person> listPerson = ListPerson.ToList();

                        Person p = listPerson.Find(new Predicate<Person>(finder.PersonPredicate));
                        if (p != null)  // Важно проверить, найден ли объект
                        {
                            p = p.CopyFromPersonDPO(personDPO);
                        }
                    }                                   

                }, (obj) => SelectedPersonDPO != null && ListPersonDPO.Count > 0));

            }
        }
       
        /// команда удаления данных по сотруднику
        private RelayCommand deletePerson;
        public RelayCommand DeletePerson
        {
            get
            {
                return deletePerson ??
                (deletePerson = new RelayCommand(obj =>
                {
                    PersonDPO person = SelectedPersonDPO;
                    MessageBoxResult result = MessageBox.Show("Удалить данные по сотруднику: \n" + person.LastName + " " + person.FirstName,

            "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);

                    if (result == MessageBoxResult.OK)
                    {
                        // удаление данных в списке отображения данных
                        ListPersonDPO.Remove(person);
                        // удаление данных в списке классов ListPerson<Person>
                        Person per = new Person();
                        per = per.CopyFromPersonDPO(person);
                        ListPerson.Remove(per);
                    }

                }, (obj) => SelectedPersonDPO != null && ListPersonDPO.Count > 0));

            }
        }
        #endregion
        public event PropertyChangedEventHandler PropertyChanged;
        [NotifyPropertyChangedInvocator]
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }
    }
}