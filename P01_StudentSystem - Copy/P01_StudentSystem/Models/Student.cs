using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace P01_StudentSystem.Models
{
    internal class Student
    {
        public int StudentId { get; set; }
        [MaxLength(100)]
        [Unicode(true)]
        public string Name { get; set; }
        [Column(TypeName="char(10)")]
        [Unicode(false)]
        public string? PhoneNumber {  get; set; }
        [Column(TypeName="DateTime")]
        public DateTime RegisteredOn { get; set; }
        public DateTime? Birthday { get; set; }
    }
}
