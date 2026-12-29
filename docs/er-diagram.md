erDiagram
    USUARIO {
        guid Id PK
        string Email UK
        string PasswordHash
        string Rol "Admin | Vendedor | Contador"
        bool Activo
    }
    CLIENTE {
        guid Id PK
        string Nombre
        string Email
        string Telefono
        string Documento UK
        string Direccion
        bool Activo
        datetime CreadoEn
    }
    PRODUCTO {
        guid Id PK
        string Sku UK
        string Nombre
        decimal PrecioUnitario
        decimal TasaImpuesto
        bool Activo
    }
    FACTURA {
        guid Id PK
        int Numero UK
        guid ClienteId FK
        guid CreadaPorUsuarioId FK
        date FechaEmision
        date FechaVencimiento
        string Estado "Borrador | Emitida | Pagada | Vencida | Anulada"
        decimal Subtotal
        decimal Impuesto
        decimal Total
        byte[] RowVersion
    }
    LINEA_FACTURA {
        guid Id PK
        guid FacturaId FK
        guid ProductoId FK
        string Descripcion
        decimal Cantidad
        decimal PrecioUnitario
        decimal TasaImpuesto
        decimal TotalLinea
    }
    PAGO {
        guid Id PK
        guid FacturaId FK
        decimal Monto
        date Fecha
        string Metodo
    }

    CLIENTE ||--o{ FACTURA : "recibe"
    USUARIO ||--o{ FACTURA : "crea"
    FACTURA ||--|{ LINEA_FACTURA : "contiene"
    PRODUCTO ||--o{ LINEA_FACTURA : "se vende en"
    FACTURA ||--o{ PAGO : "se paga con"