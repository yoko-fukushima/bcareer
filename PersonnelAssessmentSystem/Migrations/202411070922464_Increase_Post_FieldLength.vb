Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class Increase_Post_FieldLength
        Inherits DbMigration
    
        Public Overrides Sub Up()
            AlterColumn("dbo.会社役職", "役職名称", Function(c) c.String(maxLength := 80))
        End Sub
        
        Public Overrides Sub Down()
            AlterColumn("dbo.会社役職", "役職名称", Function(c) c.String(maxLength := 40))
        End Sub
    End Class
End Namespace
