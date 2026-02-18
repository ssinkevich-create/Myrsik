using AutoMapper;
using Myrsik.Data.Models;
using Myrsik.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Mapping
{
    public class ViewModelToEntityProfile : Profile
    {
        public ViewModelToEntityProfile()
        {
            CreateMap<CategoryViewModel, Category>();
            CreateMap<ProductViewModel, Product>().ForMember(p => p.Prices, opt=> opt.Ignore())
                .ForMember(p => p.Files, opt => opt.Ignore());

            CreateMap<FileViewModel, File>();
            CreateMap<CustomerViewModel, Customer>();
            CreateMap<UserViewModel, User>();
            CreateMap<UserEditViewModel, User>();

            CreateMap<OrderRequestViewModel, OrderRequest>();
            CreateMap<OrderViewModel, Order>();
        }
    }
}
