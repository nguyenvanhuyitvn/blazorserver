using System.ComponentModel.DataAnnotations;
namespace D02K16_BlazorApp_test.Model
{
	public class User
	{
		public int Id {get;set;}
		[Required (ErrorMessage ="Please fill out the name field.")]
		public string Name {get;set;}
		[Required (ErrorMessage ="Please fill out the age field")]
		[Range(0,200)]
		public int Age { get;set;}
		[Required (ErrorMessage ="Please fill out the email field")]
		public string Email { get;set;}
		[Required (ErrorMessage ="Please fill out the password field")]
		public string Password {get;set;}

	}
}
