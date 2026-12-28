CREATE TABLE Payment (
    PaymentID INT IDENTITY(1, 1) PRIMARY KEY,
    AppointmentID INT NOT NULL,
    PaymentDate DATETIME NOT NULL DEFAULT GETDATE(),
    PaymentMethodID INT NOT NULL,
    AmountPaid MONEY NOT NULL,
    Status INT NOT NULL DEFAULT 1, -- Paid = 1, Voided = 2, Refunded = 3
    Notes NVARCHAR(200) NULL,
    CONSTRAINT FK_Payment_Appointment FOREIGN KEY (AppointmentID) REFERENCES Appointment(AppointmentID),
    CONSTRAINT FK_Payment_PaymentMethod FOREIGN KEY (PaymentMethodID) REFERENCES PaymentMethod(PaymentMethodID),
    CONSTRAINT CK_Payment_Status CHECK (Status IN (1,2,3))
);