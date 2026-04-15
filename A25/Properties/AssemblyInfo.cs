using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// General Information about an assembly is controlled through the following
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.
[assembly: AssemblyTitle("A25")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("A25")]
[assembly: AssemblyCopyright("Copyright ©  2026")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Setting ComVisible to false makes the types in this assembly not visible
// to COM components.  If you need to access a type in this assembly from
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("3062f0c9-48c5-4ad3-86f1-255b109aad31")]

// Version information for an assembly consists of the following four values:
//
//      Major Version
//      Minor Version
//      Build Number
//      Revision
//
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]




// ########################## //

//create database Students;


//USE Students;

//Create Table Students(
//StudentNumber Int identity (1,1) primary key,
//StudentId As ('ST-' + Right ('000' + Cast (StudentNumber As Varchar (4)) , 4)) Persisted,
//FirstName Varchar (100),
//Birthdate date,

//Age As datediff(Year, Birthdate, Getdate())
//-case
// when dateadd (year, datediff(year, Birthdate, getdate()), birthdate) > getdate()
// then 1
// else 0
// end);


//SELECT* FROM Students;

//studentsBindingSource.Filter = $"Firstname LIKE '%{txtSearch.Text}%' or convert (StudentID, 'System.String') LIKE '% {txtSearch.Text}%'";
