using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using com.genexus;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.WebControls;
using GeneXus.Http;
using GeneXus.Procedure;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Threading;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
namespace GeneXus.Programs.wallet {
   public class iswalletaddress : GXProcedure
   {
      public iswalletaddress( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public iswalletaddress( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_transactionFileName ,
                           string aP1_address ,
                           out bool aP2_found )
      {
         this.AV16transactionFileName = aP0_transactionFileName;
         this.AV8address = aP1_address;
         this.AV12found = false ;
         initialize();
         ExecuteImpl();
         aP2_found=this.AV12found;
      }

      public bool executeUdp( string aP0_transactionFileName ,
                              string aP1_address )
      {
         execute(aP0_transactionFileName, aP1_address, out aP2_found);
         return AV12found ;
      }

      public void executeSubmit( string aP0_transactionFileName ,
                                 string aP1_address ,
                                 out bool aP2_found )
      {
         this.AV16transactionFileName = aP0_transactionFileName;
         this.AV8address = aP1_address;
         this.AV12found = false ;
         SubmitImpl();
         aP2_found=this.AV12found;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV12found = false;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV8address))) )
         {
            cleanup();
            if (true) return;
         }
         AV15StoredTransactions.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  AV16transactionFileName, out  AV11error), null);
         AV18GXV1 = 1;
         while ( AV18GXV1 <= AV15StoredTransactions.gxTpr_Transaction.Count )
         {
            AV17TransactionItem = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV15StoredTransactions.gxTpr_Transaction.Item(AV18GXV1));
            if ( StringUtil.StrCmp(StringUtil.Trim( AV17TransactionItem.gxTpr_Scriptpubkey_address), StringUtil.Trim( AV8address)) == 0 )
            {
               AV12found = true;
               cleanup();
               if (true) return;
            }
            AV18GXV1 = (int)(AV18GXV1+1);
         }
         GXt_SdtSDT_Addressess_SDT_AddressessItem1 = AV13one_sdt_address;
         new GeneXus.Programs.wallet.searchinalladdress(context ).execute(  StringUtil.Trim( AV8address), out  GXt_SdtSDT_Addressess_SDT_AddressessItem1) ;
         AV13one_sdt_address = GXt_SdtSDT_Addressess_SDT_AddressessItem1;
         if ( StringUtil.StrCmp(StringUtil.Trim( AV13one_sdt_address.gxTpr_Address), StringUtil.Trim( AV8address)) == 0 )
         {
            AV12found = true;
            cleanup();
            if (true) return;
         }
         AV14personalFile = "transactions.trn";
         if ( StringUtil.StrCmp(StringUtil.Trim( AV16transactionFileName), StringUtil.Trim( AV14personalFile)) == 0 )
         {
            new GeneXus.Programs.wallet.findchangeaddress(context ).execute(  AV16transactionFileName,  AV8address, out  AV12found, out  AV9changeChain, out  AV10changeIndex) ;
         }
         cleanup();
      }

      public override void cleanup( )
      {
         CloseCursors();
         if ( IsMain )
         {
            context.CloseConnections();
         }
         ExitApp();
      }

      public override void initialize( )
      {
         AV15StoredTransactions = new GeneXus.Programs.wallet.SdtStoredTransactions(context);
         AV11error = "";
         AV17TransactionItem = new GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem(context);
         AV13one_sdt_address = new GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem(context);
         GXt_SdtSDT_Addressess_SDT_AddressessItem1 = new GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem(context);
         AV14personalFile = "";
         /* GeneXus formulas. */
      }

      private int AV18GXV1 ;
      private long AV9changeChain ;
      private long AV10changeIndex ;
      private string AV16transactionFileName ;
      private string AV11error ;
      private string AV14personalFile ;
      private bool AV12found ;
      private string AV8address ;
      private GeneXus.Programs.wallet.SdtStoredTransactions AV15StoredTransactions ;
      private GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem AV17TransactionItem ;
      private GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem AV13one_sdt_address ;
      private GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem GXt_SdtSDT_Addressess_SDT_AddressessItem1 ;
      private bool aP2_found ;
   }

}
