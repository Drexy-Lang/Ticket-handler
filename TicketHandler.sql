create table department(
    departmentid varchar2(5) primary key,
    departmentName varchar2(60) Not Null);

create table Employees(
    Username varchar2(5) primary key,
    fullName varchar2(60) not Null,
    hiredate date not null,
    email varchar2(60) not null,
    departmentid varchar2(5)
);

alter table Employees
add constraint fk_department foreign key (departmentid)
references department(departmentid);

create table Technician(
    technicianid varchar2(5) primary key,
    specialization varchar2(60) not null
);

alter table Technician
add constraint fk_technician foreign key (technicianid)
references Employees(Username);

create table Ticket(
    ticketid varchar2(5) primary key,
    ticketSubject varchar2(60) not null,
    ticketDescription varchar2(200) not null,
    ticketStatus varchar2(20) not null,
    ticketPriority varchar2(20) not null,
    ticketCreatedDate date not null,
    ticketClosedDate date,
    createdBy varchar2(5) not null,
    assignedTo varchar2(5)
);

Alter table Ticket
add constraint fk_createdBy foreign key (createdBy)
references Employees(Username)
add constraint fk_assignedTo foreign key (assignedTo)
references Technician(technicianid);

