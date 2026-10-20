using System;
using System.Collections.Generic;
using UnityEngine;

public class CustomerManager : MonoBehaviour
{
    public event Action<CustomerResult> CustomerResultRecorded;

    private readonly List<CustomerController> activeCustomers = new();

    private int servedCount;
    private int wrongOrderCount;
    private int orderFailedCount;
    private int dirtyTableTimeoutCount;
    private int fledEncounterCount;

    public IReadOnlyList<CustomerController> ActiveCustomers =>
        activeCustomers;

    public int ActiveCustomerCount => activeCustomers.Count;

    public int ServedCount => servedCount;
    public int WrongOrderCount => wrongOrderCount;
    public int OrderFailedCount => orderFailedCount;
    public int DirtyTableTimeoutCount => dirtyTableTimeoutCount;
    public int FledEncounterCount => fledEncounterCount;

    public int PendingCustomerCount
    {
        get
        {
            int count = 0;

            foreach (CustomerController customer in activeCustomers)
            {
                if (customer != null && !customer.HasReportedResult)
                    count++;
            }

            return count;
        }
    }


    public void RegisterCustomer(CustomerController customer)
    {
        if (customer == null ||
            activeCustomers.Contains(customer))
        {
            return;
        }

        activeCustomers.Add(customer);

        customer.ResultReported += OnCustomerResultReported;
    }


    public void UnregisterCustomer(CustomerController customer)
    {
        if (customer == null)
            return;

        customer.ResultReported -= OnCustomerResultReported;

        activeCustomers.Remove(customer);
    }

    private void OnCustomerResultReported(
        CustomerController customer,
        CustomerResult result)
    {
        switch (result)
        {
            case CustomerResult.Served:
                servedCount++;
                break;

            case CustomerResult.WrongOrder:
                wrongOrderCount++;
                break;

            case CustomerResult.OrderFailed:
                orderFailedCount++;
                break;

            case CustomerResult.DirtyTableTimeout:
                dirtyTableTimeoutCount++;
                break;

            case CustomerResult.FledEncounter:
                fledEncounterCount++;
                break;
        }

        CustomerResultRecorded?.Invoke(result);

        Debug.Log(
            $"Customer Result: {result} | " +
            $"Served: {servedCount} | " +
            $"Wrong: {wrongOrderCount} | " +
            $"Failed: {orderFailedCount} | " +
            $"Dirty Table: {dirtyTableTimeoutCount} | " +
            $"Fled: {fledEncounterCount}"
        );
    }

    public void FleeAllCustomers()
    {
        foreach (CustomerController customer in activeCustomers.ToArray())
        {
            if (customer != null)
            {
                customer.FleeRestaurant();
            }
        }
    }
}