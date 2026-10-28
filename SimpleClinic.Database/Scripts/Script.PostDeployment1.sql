IF NOT EXISTS (SELECT 1 FROM Countries)
BEGIN
    INSERT INTO Countries (CountryName) VALUES 
    (N'Jordan'), (N'Saudi Arabia'), (N'United Arab Emirates'), 
    (N'Egypt'), (N'United States'), (N'United Kingdom');
END

IF NOT EXISTS (SELECT 1 FROM Specialization)
BEGIN
    INSERT INTO Specialization (SpecializationName) VALUES 
    (N'General Practice'),
    (N'Cardiology'),
    (N'Dermatology'),
    (N'Pediatrics'),
    (N'Orthopedics'),
    (N'Neurology');
END

IF NOT EXISTS (SELECT 1 FROM PaymentMethod)
BEGIN
    INSERT INTO PaymentMethod (MethodName) VALUES 
    (N'Cash'),
    (N'Credit Card'),
    (N'Debit Card'),
    (N'Insurance');
END

IF NOT EXISTS (SELECT 1 FROM Medication)
BEGIN
    INSERT INTO Medication (MedicationName, Category, DosageForm, Strength, Manufacturer, Indication, Classification) VALUES 
    (N'Paracetamol', N'Analgesic', N'Tablet', N'500 mg', N'GSK', N'Pain & Fever', N'OTC'),
    (N'Amoxicillin', N'Antibiotic', N'Capsule', N'500 mg', N'Pfizer', N'Bacterial Infection', N'Prescription'),
    (N'Ibuprofen', N'NSAID', N'Tablet', N'400 mg', N'Abbott', N'Pain & Inflammation', N'OTC'),
    (N'Omeprazole', N'Proton Pump Inhibitor', N'Capsule', N'20 mg', N'AstraZeneca', N'Acid Reflux', N'Prescription'),
    (N'Metformin', N'Antidiabetic', N'Tablet', N'850 mg', N'Novartis', N'Type 2 Diabetes', N'Prescription'),
    (N'Atorvastatin', N'Statin', N'Tablet', N'20 mg', N'Sanofi', N'High Cholesterol', N'Prescription'),
    (N'Cetirizine', N'Antihistamine', N'Tablet', N'10 mg', N'McNeil', N'Allergies', N'OTC'),
    (N'Aspirin', N'Antiplatelet', N'Tablet', N'100 mg', N'Bayer', N'Blood Thinning', N'OTC'),
    (N'Salbutamol', N'Bronchodilator', N'Inhaler', N'100 mcg', N'GSK', N'Asthma', N'Prescription'),
    (N'Loratadine', N'Antihistamine', N'Syrup', N'5 mg/5ml', N'Bayer', N'Allergies', N'OTC');
END