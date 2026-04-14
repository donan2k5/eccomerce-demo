const apiBaseUrl = (process.env.REACT_APP_API_BASE_URL || "http://localhost:5214/api").replace(/\/+$/, "");

export const variables = {
    BASE_URL: `${apiBaseUrl}/`,
    USER_API: `${apiBaseUrl}/user`,
    PRODUCT_API: `${apiBaseUrl}/product`,
    ORDER_API: `${apiBaseUrl}/order`,
    PRODUCTSIZE_API: `${apiBaseUrl}/productsize`,
    ORDERITEM_API: `${apiBaseUrl}/orderitem`,
}
