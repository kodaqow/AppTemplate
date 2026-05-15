using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace AppTemplate.Classes
{
    public class Unit : INotifyPropertyChanged
    {
        //Vytvorte vlastnost _name
        private string _name;
        //Vytvorte vlastnost _health
        private int _health;
        //Vytvorte vlastnost _mana
        private int _mana;
        //Vytvorte vlastnost _strength 
        private int _strength;



        //konstruktor s parametrami
        public Unit(string name, int health, int mana, int strength)
        {
            _name = name;
            _health = health;
            _mana = mana;
            _strength = strength;
        }



        //konstruktor bez parametru
        public Unit()
        {
            _name = "Default Name";
            _health = 100;
            _mana = 50;
            _strength = 10;
        }



        //Vytvorenie getter setter s aktualizovaním UI
        public string Name
        {
            get => _name;
            set 
            { 
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public int Health
        {
            get => _health;
            set
            {
                _health = value;
                OnPropertyChanged(nameof(Health));
            }
        }

        public int Mana
        {
            get => _mana;
            set
            {
                _mana = value;
                OnPropertyChanged(nameof(Mana));
            }
        }

        public int Strength
        {
            get => _strength;
            set
            {
                _strength = value;
                OnPropertyChanged(nameof(Strength));
            }
        }



        // Udalost, metoda OnPropertyChanged
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
