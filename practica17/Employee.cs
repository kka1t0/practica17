using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica17
{
    public enum EmploymentStatus
    {
        Active,
        OnLeave,
        Terminated
    }

    public class Employee
    {
        public string Name { get; set; }
        public DateTime? HireDate { get; set; }
        public EmploymentStatus Status { get; set; }

        public int GetYearsWorked()
        {
            if (!HireDate.HasValue)
            {
                return -1;
            }

            return DateTime.Now.Year - HireDate.Value.Year;
        }

        public override string ToString()
        {
            string experience = HireDate == null ? "Не указан" : (DateTime.Now - HireDate).ToString();
            return $"{Name}, статус: {Status}, стаж: {experience}";
        }
    }
    }
