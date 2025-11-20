<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="AdTracherWebForm.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sign Up Page</title>
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" />
</head>
<body>

    <div class="container mt-5">
        <div class="card">
            <div class="card-header">
                <h5 class="mb-0">Sign Up</h5>
            </div>
            <div class="card-body">
                <form id="formSignUp" runat="server">
                    <div class="form-group">
                        <label for="txtUsername">Username:</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" Required="true" />
                    </div>
                    <div class="form-group">
                        <label for="txtPassword">Password:</label>
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" Required="true" />
                    </div>
                    <div class="form-group">
                         <label for="txtPassword">Confirm Password:</label>
                           <asp:TextBox ID="confirmpas" runat="server" TextMode="Password" CssClass="form-control" Required="true" />
                        
                    </div>
                    <div class="form-group">
                        <asp:Button ID="btnSignUp" runat="server" Text="Sign Up" CssClass="btn btn-primary" OnClick="btnSignUp_Click" />
                    </div>
                </form>
            </div>
        </div>
    </div>

</body>
</html>
