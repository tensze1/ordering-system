# Ordering System

Ordering System is a console-based application written in C# that simulates a simple store ordering process.  
The application allows users to manage products, customers, and orders, as well as calculate the total value of an order.

This project was created to practice C# programming concepts, including object-oriented programming and basic system design.

---

## Features

- Create and manage products
- Add customers to the store system
- Create orders for customers
- Add multiple products to an order
- Calculate the total value of an order
- Console-based user interaction

---

## Technology Stack

- C#
- .NET
- Object-Oriented Programming (OOP)

---

## Project Structure

```
ordering-system
│
├── Program.cs
├── Store.cs
├── Product.cs
├── Customer.cs
├── Order.cs
├── OrderItem.cs
└── System_zamowien_w_sklepie.csproj
```

---

## Installation and Execution

### 1. Clone the repository

```bash
git clone https://github.com/your-username/ordering-system.git
```

### 2. Navigate to the project folder

```bash
cd ordering-system
```

### 3. Build the project

```bash
dotnet build
```

### 4. Run the application

```bash
dotnet run
```

---

## Usage

The application demonstrates a simple store ordering workflow.

You can:

- create products available in the store
- register customers
- create orders for customers
- add products to the orders
- calculate the total price of an order

Example output:

```
Łączna wartość zamówienia: 3740 zł
```

---

## System Design Overview

The application follows basic object-oriented design principles.

**Main components:**

- **Product** – represents a product available in the store
- **Customer** – represents a customer making orders
- **Order** – represents a customer order
- **OrderItem** – represents a product included in an order
- **Store** – manages products, customers, and orders

Simple architecture diagram:

```
Customer
   │
   │ places
   ▼
 Order ─────── contains ───────► OrderItem
   │                                 │
   │                                 │ references
   ▼                                 ▼
 Store --------------------------► Product
```

---

## Purpose of the Project

The goal of this project is to practice:

- C# programming
- Object-Oriented Programming (OOP)
- class relationships
- building a simple console application
- designing a basic order management system

---

## Possible Future Improvements

- Add a menu-based user interface
- Save data to a file or database
- Implement product search
- Add order history
- Improve error handling

---

## License

This project is available under the **MIT License**.

---

## Author

GitHub: https://github.com/your-username
