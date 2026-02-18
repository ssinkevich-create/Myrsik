using System;
using System.Linq.Expressions;
using Myrsik.Data.Models;
using Myrsik.Data.Context;
using Myrsik.Data.Interfaces;


namespace Myrsik.Data.Repositories;

public class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(DataContext context) : base(context)
    {

    }

    public override Expression<Func<Customer, bool>> Search(string searchTerm)
    {
        if (string.IsNullOrEmpty(searchTerm))
            return e => true;

        searchTerm = searchTerm.Trim();
        var phoneTerm = searchTerm.Replace("+", "").Replace(" ", "");

        return e => e.LastName.Contains(searchTerm) ||
                    e.FirstName.Contains(searchTerm) ||
                    e.MiddleName.Contains(searchTerm) || 
                    e.Phone.Contains(searchTerm) || e.Phone.Contains(phoneTerm) ||
                    e.SecondaryPhone.Contains(searchTerm) || e.SecondaryPhone.Contains(phoneTerm);
    }
}