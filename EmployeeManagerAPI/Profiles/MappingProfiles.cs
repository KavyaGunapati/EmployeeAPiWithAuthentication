using AutoMapper;
using EmployeeManagerAPI.DataAccess.Entities;
using EmployeeManagerAPI.Models.DTOs;
using EmpolyeeManagerAPI.Models.DTOs;


namespace EmployeeManagerAPI.Profiles
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {
            CreateMap<Department, DepartmentResponse>().ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.DepartmentId)).
                ForMember(dest => dest.DeptName, opt => opt.MapFrom(src => src.DepartmentName)).
                ForMember(dest => dest.DeptCode, opt => opt.MapFrom(src => src.Code));
            CreateMap<DepartmentCreate, Department>().ForMember(src => src.DepartmentName, opt => opt.MapFrom(dest => dest.DeptName))
                .ForMember(src => src.Code, opt => opt.MapFrom(dest => dest.DeptCode));


            CreateMap<EmployeeCreate, Employee>()
                           .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FName))
                           .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LName))
                           .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.OfficialEmail))
                           .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()) 
                           .AfterMap((src, dest) => dest.CreatedOn = DateTime.UtcNow);
            CreateMap<EmployeeUpdate, Employee>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LName))
                .ForMember(dest => dest.Salary, opt => opt.MapFrom(src => src.Salary))
                .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.DepartmentId));

            CreateMap<EmployeePatch, Employee>()
                .ForMember(dest => dest.FirstName, opt => { opt.PreCondition(src => src.FName != null); opt.MapFrom(src => src.FName);})
                .ForMember(dest => dest.LastName, opt => { opt.PreCondition(src => src.LName != null); opt.MapFrom(src => src.LName); })
                .ForMember(dest => dest.Salary, opt => { opt.PreCondition(src => src.Salary != null); opt.MapFrom(src => src.Salary); })
                .ForMember(dest => dest.EmployeeID, opt => { opt.PreCondition(src => src.EmployeeId != null); opt.MapFrom(src => src.EmployeeId); });

            CreateMap<Employee, EmployeeWithDepartment>().ForMember(dest => dest.FullName, opt => opt.MapFrom(src => (src.FirstName) + " " + (src.LastName)))
                .ForMember(dest => dest.EmployeeId, opt => opt.MapFrom(src => src.EmployeeID))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department!.DepartmentName))
            .ForMember(dest => dest.DepartmentCode, opt => opt.MapFrom(src => src.Department!.Code));

        }
    }
}
