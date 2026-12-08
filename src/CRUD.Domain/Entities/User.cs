using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CRUD.Domain.Entities;

public class User
{
    #region Properties

    public string Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }


    #endregion

    #region Constructors
    private void Constructor()
    { }

    private User(string id, string name, string email)
    {
        Id = id;
        Name = name;
        Email = email;
    }

    #endregion


    #region Methods

    public void Create(string name, string email)
    {
        Name = name;
        Email = email;
    }

    public void Update(string name, string email)
    {
        Name = name;
        Email = email;
    }

    #endregion

};

   
    

