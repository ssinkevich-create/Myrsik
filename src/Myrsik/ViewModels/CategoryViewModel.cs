using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class CategoryViewModel: BaseViewModel
    {
        [Required(ErrorMessage = "Please, enter name")]
        [StringLength(50, ErrorMessage = "Name of category must be more than 2 characters", MinimumLength = 2)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please, enter seo url")]
        [StringLength(50, MinimumLength = 2)]
        public string Icon { get; set; }

        [RegularExpression(@"^[a-zA-Z-\d]{2,50}$", ErrorMessage = @"Seo url может содержать только латинские буквы, цифры и символ ""-""")]
        [StringLength(50, MinimumLength = 2)]
        public string SeoUrl { get; set; }

        public string Description { get; set; }

        [StringLength(500)]
        public string SeoHeader { get; set; }

        [StringLength(500)]
        public string SeoTitle { get; set; }

        [StringLength(500)]
        public string SeoKeywords { get; set; }

        [StringLength(500)]
        public string SeoDescription { get; set; }

        public Guid? RecomendedCategoryId { get; set; }
    }

    public class CategoryIcons
    {
        public class CategoryIconItem
        {
            public String Id { get; set; }
            public String Name { get; set; }
        }

        private static CategoryIconItem[] IconsList = new CategoryIconItem[] {
            new CategoryIconItem { Id = "category-icon-none", Name = "-" },
        new CategoryIconItem { Id = "category-icon-01", Name = "Велосипед" },
        new CategoryIconItem { Id = "category-icon-02", Name = "Игровые центры" },
        new CategoryIconItem { Id = "category-icon-03", Name = "Колыбельки" },
        new CategoryIconItem { Id = "category-icon-04", Name = "Весы" },
        new CategoryIconItem { Id = "category-icon-05", Name = "Качели" },
        new CategoryIconItem { Id = "category-icon-06", Name = "Манежи" },
        new CategoryIconItem { Id = "category-icon-07", Name = "Игровые столики" },
        new CategoryIconItem { Id = "category-icon-08", Name = "Музыкальная карусель" },
        new CategoryIconItem { Id = "category-icon-09", Name = "Прыгунки" },
        new CategoryIconItem { Id = "category-icon-10", Name = "Развивающие коврики" },
        new CategoryIconItem { Id = "category-icon-11", Name = "Игрушки" },
        new CategoryIconItem { Id = "category-icon-12", Name = "Ходилки Каталки" },
        new CategoryIconItem { Id = "category-icon-13", Name = "Стульчики для кормления" },
        new CategoryIconItem { Id = "category-icon-14", Name = "Ходунки" },
        new CategoryIconItem { Id = "category-icon-15", Name = "Шезлонги" },
        new CategoryIconItem { Id = "category-icon-16", Name = "Радионяня" },
        new CategoryIconItem { Id = "category-icon-17", Name = "Автокресла" },
        new CategoryIconItem { Id = "category-icon-18", Name = "Молокоотсосы" },
        new CategoryIconItem { Id = "category-icon-19", Name = "Настольные игры" },
        new CategoryIconItem { Id = "category-icon-20", Name = "Книги на липучках" },
        new CategoryIconItem { Id = "category-icon-21", Name = "Магниты на машину" },
        new CategoryIconItem { Id = "category-icon-22", Name = "Купание" },
        new CategoryIconItem { Id = "category-icon-23", Name = "Переноски" },
        new CategoryIconItem { Id = "category-icon-24", Name = "Самокаты" },
        new CategoryIconItem { Id = "category-icon-25", Name = "Игровые консоли" },
        };

        public static CategoryIconItem[] Icons
        {
            get { return IconsList.OrderBy(x => x.Name).ToArray(); }
        }
    }


}
