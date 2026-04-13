USE [TRAINING]
GO

/****** Object:  Table [dbo].[DAILY]    Script Date: 1/28/2016 11:18:31 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[DAILY](
	[TRANDATE] [nvarchar](50) NULL,
	[OLDGT] [nvarchar](50) NULL,
	[NEWGT] [nvarchar](50) NULL,
	[DLYSALE] [nvarchar](50) NULL,
	[TOTDISC] [nvarchar](50) NULL,
	[TOTREF] [nvarchar](50) NULL,
	[TOTCAN] [nvarchar](50) NULL,
	[VAT] [nvarchar](50) NULL,
	[TENTNAME] [nvarchar](50) NULL,
	[BEGINV] [nvarchar](50) NULL,
	[ENDINV] [nvarchar](50) NULL,
	[BEGOR] [nvarchar](50) NULL,
	[ENDOR] [nvarchar](50) NULL,
	[TRANCNT] [nvarchar](50) NULL,
	[LOCALTX] [nvarchar](50) NULL,
	[SERVCHARGE] [nvarchar](50) NULL,
	[NOTAXSALE] [nvarchar](50) NULL,
	[RAWGROSS] [nvarchar](50) NULL,
	[DLYLOCTAX] [nvarchar](50) NULL,
	[OTHERS] [nvarchar](50) NULL,
	[TERMNUM] [nvarchar](50) NULL
) ON [PRIMARY]

GO

