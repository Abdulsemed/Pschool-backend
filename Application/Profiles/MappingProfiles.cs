using AutoMapper;
using Domain.DTOs.ParentsDto;
using Domain.DTOs.StudentsDto;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Profiles;
public class MappingProfiles :Profile
{
	public MappingProfiles() {
		#region Student Profile
		CreateMap<StudentModel, CreateStudentDto>().ReverseMap();
		CreateMap<StudentModel, UpdateStudentDto>().ReverseMap();
		CreateMap<StudentModel, GetAllStudentsDto>().ReverseMap();
		CreateMap<StudentModel, GetStudentDto>().ReverseMap();

		#endregion

		#region Parent Profile
		CreateMap<ParentModel, CreateParentDto>().ReverseMap();
		CreateMap<ParentModel, UpdateParentDto>().ReverseMap();
		CreateMap<ParentModel, GetAllParentsDto>().ReverseMap();
		CreateMap<ParentModel, GetParentDto>().ReverseMap();
		#endregion
	}
}
