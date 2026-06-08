project is developed by asp.net core web api .net5 

there is 3 endpoint for coupon and 3 for exception handling

1.POST /api/Coupon

{

  "code": "string",
	
  "value": 0,
	
  "minPurchaseAmount": 0,
	
  "discountType": 0,
	
  "expirationDate": "2026-06-08T19:54:42.057Z",
	
  "isActive": true
	
}




​2.DELETE /api​/Coupon​/remove

FROM QUERY string code



3.POST /api/Coupon/validation

{

  "code": "string",
	
  "purchaseAmount": 0
	
}


and exception is GET 

/api/Exception/exception

/api/Exception/notfound

/api/Exception/badrequest


for run : open project in visual studio and run SimpleCoupon.sln 

or in cmd : dotnet run
