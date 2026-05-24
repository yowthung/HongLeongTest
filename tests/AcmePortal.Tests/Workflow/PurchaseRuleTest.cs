//using AcmePortal.Common;
//using AcmePortal.Model;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AcmePortal.Tests.Workflow;

//public class PurchaseRuleTest
//{
//    [Fact]
//    public void ValidateDeactivation_NoOpenOrders_IsValid()
//    {
//        var customer = new Transaction { Id = 1, Name = "Acme" };
//        var (isValid, error) = CustomerRules.ValidateDeactivation(customer, 0);
//        Assert.True(isValid);
//        Assert.Null(error);
//    }

//    [Fact]
//    public void ValidateDeactivation_HasOpenOrders_IsInvalid()
//    {
//        var customer = new Customer { Id = 1, Name = "Acme" };
//        var (isValid, error) = CustomerRules.ValidateDeactivation(customer, 3);
//        Assert.False(isValid);
//        Assert.NotNull(error);
//    }

//    [Fact]
//    public void ValidateApproval_AddPurchase_AlwaysValid()
//    {
//        var product = new Product { Quantity = 5 };
//        var request = new ProductRequest
//        {
//            RequestType = RequestType.Add,
//            RequestedQuantity = 100,
//            Product = product
//        };

//        var (isValid, error) = ProductRequestWorkflow.ValidateApproval(request);

//        Assert.True(isValid);
//        Assert.Null(error);
//    }
//    [Fact]
//    public void ValidateApproval()
//    {
//        var product = new Product { Quantity = 5 };
//        var customer = new Customer { Id = 1, Name = "Acme" };

//        var tramsac = new Transaction { ProductId = 1 , Quantuity = 3 , DateOfPurchase= DateTime.Now, CustomerName = Chong }

//        // 1. Replenishment/Add operations are always universally accepted regardless of current balance
//        if (request.RequestType == RequestType.Add)
//        {
//            return (true, null);
//        }

//        // 2. Removal operations must strictly ensure we do not over-draft physical stock balances
//        if (request.RequestType == RequestType.Remove)
//        {
//            if (request.Product.Quantity < request.RequestedQuantity)
//            {
//                return (false, "Insufficient quantity");
//            }
//        }

//        return (true, null);
//    }
//    [Fact]
//    /// <summary>
//    /// Executes the stock mutations against the live inventory entity and refreshes transaction trace stamps.
//    /// </summary>
//    public static void ApplyQuantityChange(ProductRequest request, Product product)
//    {
//        switch (request.RequestType)
//        {
//            case RequestType.Add:
//                product.Quantity += request.RequestedQuantity;
//                break;

//            case RequestType.Remove:
//                product.Quantity -= request.RequestedQuantity;
//                break;

//            default:
//                throw new ArgumentOutOfRangeException(nameof(request.RequestType), "Unsupported transaction mode.");
//        }

//        // Keep transactional log traces accurate to the millisecond
//        product.UpdatedAt = DateTime.UtcNow;
//    }

//}