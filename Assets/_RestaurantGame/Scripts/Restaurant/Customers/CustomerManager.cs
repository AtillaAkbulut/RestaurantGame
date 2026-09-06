using System.Collections.Generic;
using UnityEngine;

public class CustomerManager : MonoBehaviour
{
    private readonly List<CustomerController> activeCustomers = new();

    public IReadOnlyList<CustomerController> ActiveCustomers => activeCustomers;

    public void RegisterCustomer(CustomerController customer)
    {
        if (customer == null)
            return;

        if (!activeCustomers.Contains(customer))
            activeCustomers.Add(customer);
    }

    public void UnregisterCustomer(CustomerController customer)
    {
        if (customer == null)
            return;

        activeCustomers.Remove(customer);
    }

    public void FleeAllCustomers()
    {
        foreach (CustomerController customer in activeCustomers.ToArray())
        {
            if (customer != null)
                customer.FleeRestaurant();
        }
    }
}