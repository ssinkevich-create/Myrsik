using AutoMapper;
using Myrsik.Data.Models;
using Myrsik.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Mapping
{
    public class EntityToViewModelProfile : Profile
    {
        public EntityToViewModelProfile()
        {
            CreateMap<Category, CategoryViewModel>();
            CreateMap<Product, ProductViewModel>().ForMember(m=> m.Files, opt => opt.Ignore());

            CreateMap<File, FileViewModel>();
            CreateMap<Customer, CustomerViewModel>();

            CreateMap<User, UserViewModel>();
            CreateMap<User, UserEditViewModel>().ForMember(dest => dest.RolesId, dest => dest.MapFrom(src => src.UserRoles.Select(r => r.Id)));

            CreateMap<OrderRequest, OrderRequestViewModel>().ForMember(dest => dest.Product, opt => opt.Ignore());
            CreateMap<Order, OrderViewModel>()
                .ForMember(dest => dest.CustomerName, opt => opt.Ignore())
                .ForMember(dest => dest.Comments, dest => dest.MapFrom(src => src.Comments.OrderByDescending(x => x.CreatedDate)));

            CreateMap<OrderComment, OrderCommentViewModel>();
        }
    }
}
