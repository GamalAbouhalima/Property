using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    internal class Student : Person
    {
        public double grade;
        public double Grade {
            get
            {
                return grade;
            }
            set { 

                if(value > 0 && value <= 4)
                {
                    grade= value;
                }
                else
                {
                    Console.WriteLine("Grade must be Grateer than 0 and less than or equal 4");
                }
            }   
        }
        public Student(string name, int id, string address,int age, double grade) : base(name, id, address,age)
        {
            Grade = grade;
        }
    
      
    }
}
