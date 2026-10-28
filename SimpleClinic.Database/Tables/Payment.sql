CREATE TABLE Payment (
    PaymentID INT IDENTITY(1, 1) PRIMARY KEY,
    AppointmentID INT NOT NULL,
    PaymentDate DATETIME NOT NULL DEFAULT GETDATE(),
    PaymentMethodID INT NOT NULL,
    AmountPaid MONEY NOT NULL,
    Notes NVARCHAR(200) NULL,
    CONSTRAINT FK_Payment_Appointment FOREIGN KEY (AppointmentID) REFERENCES Appointment(AppointmentID),
    CONSTRAINT FK_Payment_PaymentMethod FOREIGN KEY (PaymentMethodID) REFERENCES PaymentMethod(PaymentMethodID)
);