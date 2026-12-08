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

Insert into department
values(
    'D001',
    'IT Support'
);
Insert into department
values(
    'D002',
    'Customer Service'
);
Insert into department
values(
    'D003',
    'Human Resources'
);

insert into Employees
values(
    'E001',
    'John Doe',
    to_date('2020-01-15', 'YYYY-MM-DD'),
    'john.doe@example.com',
    'D001'
);

insert into Employees
values(
    'E002',
    'Jane Smith',
    to_date('2019-03-22', 'YYYY-MM-DD'),
    'jane.smith@example.com',
    'D002'
);

insert into Employees
values(
    'E003',
    'Alice Johnson',
    to_date('2021-07-10', 'YYYY-MM-DD'),
    'alice.johnson@example.com',
    'D003'
);

insert into Technician
values(
    'E001',
    'Network Specialist'
);

insert into Ticket
values(
    'T001',
    'Cannot connect to VPN',
    'User is unable to connect to the company VPN from home.',
    'Open',
    'High',
    to_date('2024-06-01', 'YYYY-MM-DD'),
    null,
    'E002',
    'E001'
);

select * from department;
select * from Employees;
select * from Technician;
select * from Ticket;

select * from employees e
left join technician t on e.username = t.technicianid;