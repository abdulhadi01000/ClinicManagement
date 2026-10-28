CREATE TABLE PaymentMethod (
    PaymentMethodID INT IDENTITY(1, 1) PRIMARY KEY,
    MethodName NVARCHAR(20) NOT NULL
);