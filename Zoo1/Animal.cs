using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo1
{
    public class Animal
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public int Age { get; set; }
        public DateTime BirthDate { get; set; }
        public string City { get; set; }


        public override string ToString()
        {
            return $"{Name} | ID: {Id} | Age: {Age} | Born: {BirthDate.ToShortDateString()} | City: {City}";
        }
    }
}
