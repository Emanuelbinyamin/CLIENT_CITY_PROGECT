using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model
{
    public class Client
    {
        public int Id { get; set; }

        // FirstName validation
        [Required(ErrorMessage = "First name is required")]
        [MinLength(2, ErrorMessage = "First name must be at least 2 characters long")]
        [MaxLength(15, ErrorMessage = "First name must be: maximum 15 characters long")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "First name must contain only English letters")]
        public string? FirstName { get; set; }

        // LastName validation
        [Required(ErrorMessage = "Last name is required")]
        [MinLength(2, ErrorMessage = "Last name must be at least 2 characters long")]
        [MaxLength(15, ErrorMessage = "Last name must be: maximum 15 characters long")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Last name must contain only English letters")]
        public string? LastName { get; set; }

        // Email validation
        [Required(ErrorMessage = "Your Email is required")]
        [MaxLength(30, ErrorMessage = "email must be: maximum 30 characters long")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format")]
        public string? Email { get; set; }

        // Password validation
        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long")]
        [MaxLength(18, ErrorMessage = "Password must be: maximum 18 characters long")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$", ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character.")]
        public string? Password { get; set; }

        // BirthYear validation
        [Required(ErrorMessage = "Birth year is required")]
        [Range(1000, 9999, ErrorMessage = "Birth year must be a 4-digit number")]
        [ValidBirthYear] // Assuming custom validation attribute exists for birth year
        public int BirthYear { get; set; }

        public string FullName { get; set; }
        public DateTime Start { get; set; } // תאריך התחלה
        public DateTime End { get; set; } // תאריך סיום
        public bool IsComplete { get; set; } // מאפיין : האם בוצע

        // מאפיין תביא לי מידע // lamda expression.
        public int Age => DateTime.Now.Year - BirthYear; // Age changes every year


        /// <summary>
        public City? City { get; set; } = new City();
        /// </summary>

        // Default constructor
        public Client() { }

        // Constructor with Email and Password
        public Client(int id, string firstName, string lastName, int birthYear, string email, string password, City? city)
        {
            Id = id;

            // Convert first letter of FirstName and LastName to uppercase
            FirstName = char.ToUpper(firstName[0]) + firstName.Substring(1).ToLower();
            LastName = char.ToUpper(lastName[0]) + lastName.Substring(1).ToLower();

            BirthYear = birthYear;
            Email = email;
            Password = password;

            City = city;
            // Set FullName with the modified FirstName and LastName
            FullName = FirstName + " " + LastName;

            // when purchesing or selecting item...
            Start = DateTime.Now;
            End = DateTime.Now;
            IsComplete = false;
        }



        // Method to update the completion time
        public void updatesTIME_itemIsComplete_IF(bool isComplete)
        {
            this.IsComplete = isComplete;
            if (isComplete)
            {
                this.End = DateTime.Now;
            }
            else
            {
                this.End = DateTime.MinValue;
            }
        }
    }

}
