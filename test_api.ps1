param(
    [string]$BaseUrl = "http://localhost:5019"
)

$ErrorActionPreference = "Continue"

Write-Host "====================================================" -ForegroundColor Cyan
Write-Host "     Automated REST API DTO Test Suite Runner       " -ForegroundColor Cyan
Write-Host "     Target URL: $BaseUrl" -ForegroundColor Cyan
Write-Host "====================================================" -ForegroundColor Cyan

$results = @()

function Run-Test {
    param(
        [string]$Name,
        [string]$Method,
        [string]$Url,
        [object]$Body = $null,
        [int]$ExpectedStatus
    )

    $params = @{
        Uri = $Url
        Method = $Method
        ContentType = "application/json; charset=utf-8"
        Headers = @{ Accept = "application/json" }
        UseBasicParsing = $true
    }

    if ($Body) {
        $params.Body = ($Body | ConvertTo-Json -Depth 5 -Compress)
    }

    $actualStatus = 0
    $responseBody = $null

    try {
        $response = Invoke-WebRequest @params -ErrorAction Stop
        $actualStatus = [int]$response.StatusCode
        $responseBody = $response.Content
    }
    catch {
        if ($_.Exception.Response) {
            $actualStatus = [int]$_.Exception.Response.StatusCode
            $stream = $_.Exception.Response.GetResponseStream()
            if ($stream) {
                $reader = New-Object System.IO.StreamReader($stream)
                $responseBody = $reader.ReadToEnd()
            }
        }
        else {
            $responseBody = $_.Exception.Message
        }
    }

    $isPass = ($actualStatus -eq $ExpectedStatus)
    $statusColor = if ($isPass) { "Green" } else { "Red" }
    $statusText = if ($isPass) { "PASS" } else { "FAIL" }

    Write-Host "[$statusText] $Name : $Method $Url -> Expected $ExpectedStatus, Got $actualStatus" -ForegroundColor $statusColor

    $script:results += [PSCustomObject]@{
        Name = $Name
        Method = $Method
        Endpoint = $Url.Replace($BaseUrl, "")
        Expected = $ExpectedStatus
        Actual = $actualStatus
        Status = $statusText
        Response = $responseBody
    }

    return @{
        Status = $actualStatus
        Body = $responseBody
    }
}

# -----------------------------------------------------------
# 1. CATEGORIES TESTS
# -----------------------------------------------------------
Write-Host "`n--- 1. CATEGORIES API ---" -ForegroundColor Yellow
$catList = Run-Test "Categories: GET List" "GET" "$BaseUrl/api/categories?page=1&pageSize=10" -ExpectedStatus 200

$uniqueCatName = "CatTest_" + (Get-Random)
$createCatRes = Run-Test "Categories: POST Create" "POST" "$BaseUrl/api/categories" -Body @{
    categoryName = $uniqueCatName
    categoryDescription = "Test category description"
} -ExpectedStatus 201

$createdCatId = 0
if ($createCatRes.Body) {
    try {
        $catObj = $createCatRes.Body | ConvertFrom-Json
        $createdCatId = $catObj.id
    } catch {}
}

if ($createdCatId -gt 0) {
    Run-Test "Categories: GET by ID" "GET" "$BaseUrl/api/categories/$createdCatId" -ExpectedStatus 200
    
    Run-Test "Categories: PUT Update" "PUT" "$BaseUrl/api/categories/$createdCatId" -Body @{
        categoryName = ($uniqueCatName + " Upd")
        categoryDescription = "Updated category description"
    } -ExpectedStatus 204

    Run-Test "Categories: PATCH Update" "PATCH" "$BaseUrl/api/categories/$createdCatId" -Body @{
        categoryDescription = "Patched category description"
    } -ExpectedStatus 204

    Run-Test "Categories: DELETE" "DELETE" "$BaseUrl/api/categories/$createdCatId" -ExpectedStatus 204
    Run-Test "Categories: GET After Delete" "GET" "$BaseUrl/api/categories/$createdCatId" -ExpectedStatus 404
}

Run-Test "Categories: POST Invalid (400)" "POST" "$BaseUrl/api/categories" -Body @{
    categoryName = ""
} -ExpectedStatus 400


# -----------------------------------------------------------
# 2. ROLES TESTS
# -----------------------------------------------------------
Write-Host "`n--- 2. ROLES API ---" -ForegroundColor Yellow
$rolesListRes = Run-Test "Roles: GET List" "GET" "$BaseUrl/api/roles?page=1&pageSize=10" -ExpectedStatus 200
$validRoleId = 2
try {
    $rolesArr = $rolesListRes.Body | ConvertFrom-Json
    if ($rolesArr.Count -gt 0) {
        $validRoleId = $rolesArr[0].id
    }
} catch {}

$uniqueRoleName = "RoleTest_" + (Get-Random)
$createRoleRes = Run-Test "Roles: POST Create" "POST" "$BaseUrl/api/roles" -Body @{
    roleName = $uniqueRoleName
} -ExpectedStatus 201

$createdRoleId = 0
if ($createRoleRes.Body) {
    try {
        $roleObj = $createRoleRes.Body | ConvertFrom-Json
        $createdRoleId = $roleObj.id
    } catch {}
}

if ($createdRoleId -gt 0) {
    Run-Test "Roles: GET by ID" "GET" "$BaseUrl/api/roles/$createdRoleId" -ExpectedStatus 200

    Run-Test "Roles: PUT Update" "PUT" "$BaseUrl/api/roles/$createdRoleId" -Body @{
        roleName = ($uniqueRoleName + " Upd")
    } -ExpectedStatus 204

    Run-Test "Roles: PATCH Update" "PATCH" "$BaseUrl/api/roles/$createdRoleId" -Body @{
        roleName = ($uniqueRoleName + " Ptch")
    } -ExpectedStatus 204

    Run-Test "Roles: DELETE" "DELETE" "$BaseUrl/api/roles/$createdRoleId" -ExpectedStatus 204
    Run-Test "Roles: GET After Delete" "GET" "$BaseUrl/api/roles/$createdRoleId" -ExpectedStatus 404
}

Run-Test "Roles: POST Invalid (400)" "POST" "$BaseUrl/api/roles" -Body @{
    roleName = ""
} -ExpectedStatus 400


# -----------------------------------------------------------
# 3. USERS TESTS
# -----------------------------------------------------------
Write-Host "`n--- 3. USERS API ---" -ForegroundColor Yellow
Run-Test "Users: GET List" "GET" "$BaseUrl/api/users?page=1&pageSize=10" -ExpectedStatus 200

$uniqueLogin = "user_" + (Get-Random)
$createUserRes = Run-Test "Users: POST Create" "POST" "$BaseUrl/api/users" -Body @{
    userLogin = $uniqueLogin
    password = "SuperPassword123"
    roleId = $validRoleId
} -ExpectedStatus 201

$createdUserId = 0
if ($createUserRes.Body) {
    try {
        $userObj = $createUserRes.Body | ConvertFrom-Json
        $createdUserId = $userObj.id
    } catch {}
}

if ($createdUserId -gt 0) {
    Run-Test "Users: GET by ID" "GET" "$BaseUrl/api/users/$createdUserId" -ExpectedStatus 200

    Run-Test "Users: PUT Update" "PUT" "$BaseUrl/api/users/$createdUserId" -Body @{
        userLogin = ($uniqueLogin + "_upd")
        password = "NewPassword456"
        roleId = $validRoleId
    } -ExpectedStatus 204

    Run-Test "Users: PATCH Update" "PATCH" "$BaseUrl/api/users/$createdUserId" -Body @{
        userLogin = ($uniqueLogin + "_ptch")
    } -ExpectedStatus 204

    Run-Test "Users: DELETE" "DELETE" "$BaseUrl/api/users/$createdUserId" -ExpectedStatus 204
    Run-Test "Users: GET After Delete" "GET" "$BaseUrl/api/users/$createdUserId" -ExpectedStatus 404
}

Run-Test "Users: POST Invalid (400)" "POST" "$BaseUrl/api/users" -Body @{
    userLogin = "u"
    password = "1"
    roleId = 0
} -ExpectedStatus 400


# -----------------------------------------------------------
# 4. PRODUCTS TESTS
# -----------------------------------------------------------
Write-Host "`n--- 4. PRODUCTS API ---" -ForegroundColor Yellow
Run-Test "Products: GET List" "GET" "$BaseUrl/api/products?page=1&pageSize=10" -ExpectedStatus 200

# Create helper category
$prodCatRes = Run-Test "Products Helper: Create Cat" "POST" "$BaseUrl/api/categories" -Body @{
    categoryName = "ProdCat_" + (Get-Random)
    categoryDescription = "Category for product test"
} -ExpectedStatus 201
$helperCatId = ($prodCatRes.Body | ConvertFrom-Json).id

$createProdRes = Run-Test "Products: POST Create" "POST" "$BaseUrl/api/products" -Body @{
    productName = "Test Product " + (Get-Random)
    productDescription = "Detailed description for product"
    productPrice = 1599.99
    productStockQuantity = 50
    categoryId = $helperCatId
} -ExpectedStatus 201

$createdProdId = 0
if ($createProdRes.Body) {
    try {
        $createdProdId = ($createProdRes.Body | ConvertFrom-Json).id
    } catch {}
}

if ($createdProdId -gt 0) {
    Run-Test "Products: GET by ID" "GET" "$BaseUrl/api/products/$createdProdId" -ExpectedStatus 200

    Run-Test "Products: PUT Update" "PUT" "$BaseUrl/api/products/$createdProdId" -Body @{
        productName = "Product Updated " + (Get-Random)
        productDescription = "Updated detailed description"
        productPrice = 1999.00
        productStockQuantity = 60
        categoryId = $helperCatId
    } -ExpectedStatus 204

    Run-Test "Products: PATCH Update" "PATCH" "$BaseUrl/api/products/$createdProdId" -Body @{
        productPrice = 1850.00
    } -ExpectedStatus 204

    Run-Test "Products: DELETE" "DELETE" "$BaseUrl/api/products/$createdProdId" -ExpectedStatus 204
    Run-Test "Products: GET After Delete" "GET" "$BaseUrl/api/products/$createdProdId" -ExpectedStatus 404
}

Run-Test "Products: POST Invalid (400)" "POST" "$BaseUrl/api/products" -Body @{
    productName = ""
    productPrice = -10
} -ExpectedStatus 400

# Cleanup helper category
if ($helperCatId -gt 0) {
    Run-Test "Cleanup: Delete helper category" "DELETE" "$BaseUrl/api/categories/$helperCatId" -ExpectedStatus 204
}


# -----------------------------------------------------------
# 5. CARTS & CART ITEMS TESTS
# -----------------------------------------------------------
Write-Host "`n--- 5. CARTS & CART ITEMS API ---" -ForegroundColor Yellow
Run-Test "Carts: GET List" "GET" "$BaseUrl/api/carts?page=1&pageSize=10" -ExpectedStatus 200

# Create user for cart
$userForCartRes = Run-Test "Carts Helper: Create User" "POST" "$BaseUrl/api/users" -Body @{
    userLogin = "cart_user_" + (Get-Random)
    password = "CartPassword123"
    roleId = $validRoleId
} -ExpectedStatus 201
$cartUserId = ($userForCartRes.Body | ConvertFrom-Json).id

$createCartRes = Run-Test "Carts: POST Create" "POST" "$BaseUrl/api/carts" -Body @{
    userId = $cartUserId
} -ExpectedStatus 201
$createdCartId = ($createCartRes.Body | ConvertFrom-Json).id

if ($createdCartId -gt 0) {
    Run-Test "Carts: GET by ID" "GET" "$BaseUrl/api/carts/$createdCartId" -ExpectedStatus 200

    # Create category and product for cart item
    $ciCatRes = Run-Test "CartItem Helper: Create Cat" "POST" "$BaseUrl/api/categories" -Body @{
        categoryName = "CICat_" + (Get-Random)
    } -ExpectedStatus 201
    $ciCatId = ($ciCatRes.Body | ConvertFrom-Json).id

    $ciProdRes = Run-Test "CartItem Helper: Create Prod" "POST" "$BaseUrl/api/products" -Body @{
        productName = "Product for cart " + (Get-Random)
        productDescription = "Description of cart item product"
        productPrice = 500.00
        productStockQuantity = 20
        categoryId = $ciCatId
    } -ExpectedStatus 201
    $ciProdId = ($ciProdRes.Body | ConvertFrom-Json).id

    # CartItems CRUD
    Run-Test "CartItems: GET List" "GET" "$BaseUrl/api/cart-items?page=1&pageSize=10" -ExpectedStatus 200

    $createCIRes = Run-Test "CartItems: POST Create" "POST" "$BaseUrl/api/cart-items" -Body @{
        cartId = $createdCartId
        userId = "$cartUserId"
        productId = $ciProdId
        cartItemQuantity = 2
    } -ExpectedStatus 201
    $createdCIId = ($createCIRes.Body | ConvertFrom-Json).id

    if ($createdCIId -gt 0) {
        Run-Test "CartItems: GET by ID" "GET" "$BaseUrl/api/cart-items/$createdCIId" -ExpectedStatus 200

        Run-Test "CartItems: PUT Update" "PUT" "$BaseUrl/api/cart-items/$createdCIId" -Body @{
            cartId = $createdCartId
            userId = "$cartUserId"
            productId = $ciProdId
            cartItemQuantity = 5
        } -ExpectedStatus 204

        Run-Test "CartItems: PATCH Update" "PATCH" "$BaseUrl/api/cart-items/$createdCIId" -Body @{
            cartItemQuantity = 3
        } -ExpectedStatus 204

        Run-Test "CartItems: DELETE" "DELETE" "$BaseUrl/api/cart-items/$createdCIId" -ExpectedStatus 204
        Run-Test "CartItems: GET After Delete" "GET" "$BaseUrl/api/cart-items/$createdCIId" -ExpectedStatus 404
    }

    Run-Test "Carts: DELETE" "DELETE" "$BaseUrl/api/carts/$createdCartId" -ExpectedStatus 204
    Run-Test "Carts: GET After Delete" "GET" "$BaseUrl/api/carts/$createdCartId" -ExpectedStatus 404

    # Cleanup
    Run-Test "Cleanup: Delete CI product" "DELETE" "$BaseUrl/api/products/$ciProdId" -ExpectedStatus 204
    Run-Test "Cleanup: Delete CI category" "DELETE" "$BaseUrl/api/categories/$ciCatId" -ExpectedStatus 204
    Run-Test "Cleanup: Delete cart user" "DELETE" "$BaseUrl/api/users/$cartUserId" -ExpectedStatus 204
}


# -----------------------------------------------------------
# 6. ORDERS & ORDER ITEMS TESTS
# -----------------------------------------------------------
Write-Host "`n--- 6. ORDERS & ORDER ITEMS API ---" -ForegroundColor Yellow
Run-Test "Orders: GET List" "GET" "$BaseUrl/api/orders?page=1&pageSize=10" -ExpectedStatus 200

# Create user for order
$userForOrderRes = Run-Test "Orders Helper: Create User" "POST" "$BaseUrl/api/users" -Body @{
    userLogin = "order_user_" + (Get-Random)
    password = "OrderPassword123"
    roleId = $validRoleId
} -ExpectedStatus 201
$orderUserId = ($userForOrderRes.Body | ConvertFrom-Json).id

$createOrderRes = Run-Test "Orders: POST Create" "POST" "$BaseUrl/api/orders" -Body @{
    userId = $orderUserId
    orderTotalAmount = 3500.00
    orderStatus = "Pending"
} -ExpectedStatus 201
$createdOrderId = ($createOrderRes.Body | ConvertFrom-Json).id

if ($createdOrderId -gt 0) {
    Run-Test "Orders: GET by ID" "GET" "$BaseUrl/api/orders/$createdOrderId" -ExpectedStatus 200

    Run-Test "Orders: PUT Update" "PUT" "$BaseUrl/api/orders/$createdOrderId" -Body @{
        userId = $orderUserId
        orderTotalAmount = 4000.00
        orderStatus = "Shipped"
    } -ExpectedStatus 204

    Run-Test "Orders: PATCH Update" "PATCH" "$BaseUrl/api/orders/$createdOrderId" -Body @{
        orderStatus = "Completed"
    } -ExpectedStatus 204

    # Create category and product for OrderItem
    $oiCatRes = Run-Test "OrderItem Helper: Create Cat" "POST" "$BaseUrl/api/categories" -Body @{
        categoryName = "OICat_" + (Get-Random)
    } -ExpectedStatus 201
    $oiCatId = ($oiCatRes.Body | ConvertFrom-Json).id

    $oiProdRes = Run-Test "OrderItem Helper: Create Prod" "POST" "$BaseUrl/api/products" -Body @{
        productName = "Product for order " + (Get-Random)
        productDescription = "Description of order item product"
        productPrice = 1200.00
        productStockQuantity = 15
        categoryId = $oiCatId
    } -ExpectedStatus 201
    $oiProdId = ($oiProdRes.Body | ConvertFrom-Json).id

    # OrderItems CRUD
    Run-Test "OrderItems: GET List" "GET" "$BaseUrl/api/order-items?page=1&pageSize=10" -ExpectedStatus 200

    $createOIRes = Run-Test "OrderItems: POST Create" "POST" "$BaseUrl/api/order-items" -Body @{
        orderId = $createdOrderId
        productId = $oiProdId
        orderItemQuantity = 2
        orderItemPriceAtPurchase = 1200.00
    } -ExpectedStatus 201
    $createdOIId = ($createOIRes.Body | ConvertFrom-Json).id

    if ($createdOIId -gt 0) {
        Run-Test "OrderItems: GET by ID" "GET" "$BaseUrl/api/order-items/$createdOIId" -ExpectedStatus 200

        Run-Test "OrderItems: PUT Update" "PUT" "$BaseUrl/api/order-items/$createdOIId" -Body @{
            orderId = $createdOrderId
            productId = $oiProdId
            orderItemQuantity = 3
            orderItemPriceAtPurchase = 1150.00
        } -ExpectedStatus 204

        Run-Test "OrderItems: PATCH Update" "PATCH" "$BaseUrl/api/order-items/$createdOIId" -Body @{
            orderItemQuantity = 4
        } -ExpectedStatus 204

        Run-Test "OrderItems: DELETE" "DELETE" "$BaseUrl/api/order-items/$createdOIId" -ExpectedStatus 204
        Run-Test "OrderItems: GET After Delete" "GET" "$BaseUrl/api/order-items/$createdOIId" -ExpectedStatus 404
    }

    Run-Test "Orders: DELETE" "DELETE" "$BaseUrl/api/orders/$createdOrderId" -ExpectedStatus 204
    Run-Test "Orders: GET After Delete" "GET" "$BaseUrl/api/orders/$createdOrderId" -ExpectedStatus 404

    # Cleanup
    Run-Test "Cleanup: Delete OI product" "DELETE" "$BaseUrl/api/products/$oiProdId" -ExpectedStatus 204
    Run-Test "Cleanup: Delete OI category" "DELETE" "$BaseUrl/api/categories/$oiCatId" -ExpectedStatus 204
    Run-Test "Cleanup: Delete order user" "DELETE" "$BaseUrl/api/users/$orderUserId" -ExpectedStatus 204
}

# -----------------------------------------------------------
# SUMMARY
# -----------------------------------------------------------
$totalCount = $script:results.Count
$passedCount = ($script:results | Where-Object { $_.Status -eq "PASS" }).Count
$failedCount = ($script:results | Where-Object { $_.Status -eq "FAIL" }).Count

Write-Host "`n====================================================" -ForegroundColor Cyan
Write-Host "                  TEST SUMMARY                      " -ForegroundColor Cyan
Write-Host "Total Tests:   $totalCount" -ForegroundColor White
Write-Host "Passed Tests:  $passedCount" -ForegroundColor Green
Write-Host "Failed Tests:  $failedCount" -ForegroundColor $(if ($failedCount -eq 0) { "Green" } else { "Red" })
Write-Host "====================================================" -ForegroundColor Cyan

if ($failedCount -gt 0) {
    Write-Host "`nFailed Tests List:" -ForegroundColor Red
    $script:results | Where-Object { $_.Status -eq "FAIL" } | Format-Table -Property Name, Method, Endpoint, Expected, Actual
    exit 1
} else {
    Write-Host "`nALL API TESTS PASSED SUCCESSFULLY!" -ForegroundColor Green
    exit 0
}
