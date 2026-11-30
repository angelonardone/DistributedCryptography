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
   public class gettransactionsfromservice : GXProcedure
   {
      public gettransactionsfromservice( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public gettransactionsfromservice( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_transactionFileName ,
                           SdtGxGetAddressess aP1_addressess_to_look_for ,
                           out GeneXus.Programs.wallet.SdtStoredTransactions aP2_StoredTransactions ,
                           out string aP3_error )
      {
         this.AV58transactionFileName = aP0_transactionFileName;
         this.AV36addressess_to_look_for = aP1_addressess_to_look_for;
         this.AV33StoredTransactions = new GeneXus.Programs.wallet.SdtStoredTransactions(context) ;
         this.AV13error = "" ;
         initialize();
         ExecuteImpl();
         aP2_StoredTransactions=this.AV33StoredTransactions;
         aP3_error=this.AV13error;
      }

      public string executeUdp( string aP0_transactionFileName ,
                                SdtGxGetAddressess aP1_addressess_to_look_for ,
                                out GeneXus.Programs.wallet.SdtStoredTransactions aP2_StoredTransactions )
      {
         execute(aP0_transactionFileName, aP1_addressess_to_look_for, out aP2_StoredTransactions, out aP3_error);
         return AV13error ;
      }

      public void executeSubmit( string aP0_transactionFileName ,
                                 SdtGxGetAddressess aP1_addressess_to_look_for ,
                                 out GeneXus.Programs.wallet.SdtStoredTransactions aP2_StoredTransactions ,
                                 out string aP3_error )
      {
         this.AV58transactionFileName = aP0_transactionFileName;
         this.AV36addressess_to_look_for = aP1_addressess_to_look_for;
         this.AV33StoredTransactions = new GeneXus.Programs.wallet.SdtStoredTransactions(context) ;
         this.AV13error = "" ;
         SubmitImpl();
         aP2_StoredTransactions=this.AV33StoredTransactions;
         aP3_error=this.AV13error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         new GeneXus.Programs.wallet.detectdroppedpayments(context ).execute(  AV58transactionFileName, out  AV62dropError) ;
         GXt_char1 = AV13error;
         new GeneXus.Programs.wallet.gettransctionsfromlocaldb(context ).execute(  AV36addressess_to_look_for, out  AV38transactionsFromService, out  GXt_char1) ;
         AV13error = GXt_char1;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
         {
            AV33StoredTransactions = new GeneXus.Programs.wallet.SdtStoredTransactions(context);
            AV45transactionsFromFile.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  AV58transactionFileName, out  AV13error), null);
            AV67GXV1 = 1;
            while ( AV67GXV1 <= AV45transactionsFromFile.gxTpr_Transaction.Count )
            {
               AV50oneTempTransactionFromFile = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV45transactionsFromFile.gxTpr_Transaction.Item(AV67GXV1));
               AV51found = false;
               AV68GXV2 = 1;
               while ( AV68GXV2 <= AV38transactionsFromService.gxTpr_Transaction.Count )
               {
                  AV43transaction = ((SdtGxTransactionItem)AV38transactionsFromService.gxTpr_Transaction.Item(AV68GXV2));
                  if ( ( StringUtil.StrCmp(AV50oneTempTransactionFromFile.gxTpr_Transactionid, AV43transaction.gxTpr_Transactionid) == 0 ) && ( AV50oneTempTransactionFromFile.gxTpr_N == AV43transaction.gxTpr_N ) )
                  {
                     AV51found = true;
                     if (true) break;
                  }
                  AV68GXV2 = (int)(AV68GXV2+1);
               }
               if ( ! AV51found )
               {
                  AV60alreadyAdded = false;
                  AV69GXV3 = 1;
                  while ( AV69GXV3 <= AV33StoredTransactions.gxTpr_Transaction.Count )
                  {
                     AV61checkTx = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV33StoredTransactions.gxTpr_Transaction.Item(AV69GXV3));
                     if ( ( StringUtil.StrCmp(AV61checkTx.gxTpr_Transactionid, AV50oneTempTransactionFromFile.gxTpr_Transactionid) == 0 ) && ( AV61checkTx.gxTpr_N == AV50oneTempTransactionFromFile.gxTpr_N ) )
                     {
                        AV60alreadyAdded = true;
                        if (true) break;
                     }
                     AV69GXV3 = (int)(AV69GXV3+1);
                  }
                  if ( ! AV60alreadyAdded )
                  {
                     AV33StoredTransactions.gxTpr_Transaction.Add(AV50oneTempTransactionFromFile, 0);
                  }
               }
               AV67GXV1 = (int)(AV67GXV1+1);
            }
            AV70GXV4 = 1;
            while ( AV70GXV4 <= AV38transactionsFromService.gxTpr_Transaction.Count )
            {
               AV43transaction = ((SdtGxTransactionItem)AV38transactionsFromService.gxTpr_Transaction.Item(AV70GXV4));
               AV60alreadyAdded = false;
               AV71GXV5 = 1;
               while ( AV71GXV5 <= AV33StoredTransactions.gxTpr_Transaction.Count )
               {
                  AV61checkTx = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV33StoredTransactions.gxTpr_Transaction.Item(AV71GXV5));
                  if ( ( StringUtil.StrCmp(AV61checkTx.gxTpr_Transactionid, AV43transaction.gxTpr_Transactionid) == 0 ) && ( AV61checkTx.gxTpr_N == AV43transaction.gxTpr_N ) )
                  {
                     AV60alreadyAdded = true;
                     if (true) break;
                  }
                  AV71GXV5 = (int)(AV71GXV5+1);
               }
               if ( AV60alreadyAdded )
               {
               }
               else
               {
                  AV51found = false;
                  AV59tempDesctiption = "";
                  AV72GXV6 = 1;
                  while ( AV72GXV6 <= AV45transactionsFromFile.gxTpr_Transaction.Count )
                  {
                     AV50oneTempTransactionFromFile = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV45transactionsFromFile.gxTpr_Transaction.Item(AV72GXV6));
                     if ( ( StringUtil.StrCmp(AV50oneTempTransactionFromFile.gxTpr_Transactionid, AV43transaction.gxTpr_Transactionid) == 0 ) && ( AV50oneTempTransactionFromFile.gxTpr_N == AV43transaction.gxTpr_N ) )
                     {
                        AV53oneFoundTransactionFromFile = (GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)(AV50oneTempTransactionFromFile.Clone());
                        if ( AV43transaction.gxTpr_Confirmations > AV50oneTempTransactionFromFile.gxTpr_Confirmations )
                        {
                           AV53oneFoundTransactionFromFile.gxTpr_Confirmations = AV43transaction.gxTpr_Confirmations;
                           AV53oneFoundTransactionFromFile.gxTpr_Datetime = AV43transaction.gxTpr_Datetime;
                        }
                        AV59tempDesctiption = AV50oneTempTransactionFromFile.gxTpr_Description;
                        AV51found = true;
                        if (true) break;
                     }
                     AV72GXV6 = (int)(AV72GXV6+1);
                  }
                  if ( ! AV51found )
                  {
                     /* Execute user subroutine: 'CREATE FROM SERVICE' */
                     S111 ();
                     if ( returnInSub )
                     {
                        cleanup();
                        if (true) return;
                     }
                  }
                  else
                  {
                     if ( String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV43transaction.gxTpr_Used.gxTpr_Usedid))) )
                     {
                        AV33StoredTransactions.gxTpr_Transaction.Add(AV53oneFoundTransactionFromFile, 0);
                     }
                     else
                     {
                        /* Execute user subroutine: 'CREATE FROM SERVICE' */
                        S111 ();
                        if ( returnInSub )
                        {
                           cleanup();
                           if (true) return;
                        }
                     }
                  }
               }
               AV70GXV4 = (int)(AV70GXV4+1);
            }
            GXt_char1 = AV13error;
            new GeneXus.Programs.wallet.savejsonencfile(context ).execute(  AV58transactionFileName,  AV33StoredTransactions.ToJSonString(false, true), out  GXt_char1) ;
            AV13error = GXt_char1;
         }
         cleanup();
      }

      protected void S111( )
      {
         /* 'CREATE FROM SERVICE' Routine */
         returnInSub = false;
         AV47oneTransactionFromFile = new GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem(context);
         AV47oneTransactionFromFile.gxTpr_Description = StringUtil.Trim( AV59tempDesctiption);
         AV47oneTransactionFromFile.gxTpr_Transactionid = AV43transaction.gxTpr_Transactionid;
         AV47oneTransactionFromFile.gxTpr_N = AV43transaction.gxTpr_N;
         AV47oneTransactionFromFile.gxTpr_Value = AV43transaction.gxTpr_Value;
         AV47oneTransactionFromFile.gxTpr_Scriptpubkey_address = AV43transaction.gxTpr_Scriptpubkey_address;
         AV47oneTransactionFromFile.gxTpr_Datetime = AV43transaction.gxTpr_Datetime;
         if ( AV51found )
         {
            AV47oneTransactionFromFile.gxTpr_Addresscreationsequence = AV53oneFoundTransactionFromFile.gxTpr_Addresscreationsequence;
            AV47oneTransactionFromFile.gxTpr_Addressgeneratedtype = AV53oneFoundTransactionFromFile.gxTpr_Addressgeneratedtype;
         }
         else
         {
            GXt_SdtSDT_Addressess_SDT_AddressessItem2 = AV52one_sdt_address;
            new GeneXus.Programs.wallet.searchinalladdress(context ).execute(  AV43transaction.gxTpr_Scriptpubkey_address, out  GXt_SdtSDT_Addressess_SDT_AddressessItem2) ;
            AV52one_sdt_address = GXt_SdtSDT_Addressess_SDT_AddressessItem2;
            if ( StringUtil.StrCmp(StringUtil.Trim( AV52one_sdt_address.gxTpr_Address), StringUtil.Trim( AV43transaction.gxTpr_Scriptpubkey_address)) == 0 )
            {
               AV47oneTransactionFromFile.gxTpr_Addresscreationsequence = (short)(AV52one_sdt_address.gxTpr_Creationsequence);
               AV47oneTransactionFromFile.gxTpr_Addressgeneratedtype = AV52one_sdt_address.gxTpr_Generatedtype;
            }
            else
            {
               AV66personalFile = "transactions.trn";
               AV65isChange = false;
               if ( StringUtil.StrCmp(StringUtil.Trim( AV58transactionFileName), StringUtil.Trim( AV66personalFile)) == 0 )
               {
                  new GeneXus.Programs.wallet.findchangeaddress(context ).execute(  AV58transactionFileName,  AV43transaction.gxTpr_Scriptpubkey_address, out  AV65isChange, out  AV63changeChain, out  AV64changeIndex) ;
               }
               if ( AV65isChange )
               {
                  AV47oneTransactionFromFile.gxTpr_Addresscreationsequence = (short)(AV64changeIndex);
                  AV47oneTransactionFromFile.gxTpr_Addressgeneratedtype = (short)(AV63changeChain);
               }
               else
               {
                  AV47oneTransactionFromFile.gxTpr_Addresscreationsequence = (short)(AV52one_sdt_address.gxTpr_Creationsequence);
                  AV47oneTransactionFromFile.gxTpr_Addressgeneratedtype = AV52one_sdt_address.gxTpr_Generatedtype;
               }
            }
         }
         AV47oneTransactionFromFile.gxTpr_Usedin.gxTpr_Transactionid = AV43transaction.gxTpr_Used.gxTpr_Usedid;
         AV47oneTransactionFromFile.gxTpr_Usedin.gxTpr_N = AV43transaction.gxTpr_Used.gxTpr_Usedn;
         AV47oneTransactionFromFile.gxTpr_Usedin.gxTpr_Datetime = AV43transaction.gxTpr_Used.gxTpr_Useddatetime;
         AV47oneTransactionFromFile.gxTpr_Confirmations = AV43transaction.gxTpr_Confirmations;
         AV73GXV7 = 1;
         while ( AV73GXV7 <= AV43transaction.gxTpr_Used.gxTpr_Usedto.Count )
         {
            AV48oneUsedServiceAddress = ((SdtGXUsedToItem)AV43transaction.gxTpr_Used.gxTpr_Usedto.Item(AV73GXV7));
            AV49oneUsedTransactionFromFile = new GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem_UsedIn_UsedToItem(context);
            AV49oneUsedTransactionFromFile.gxTpr_Scriptpubkey_address = AV48oneUsedServiceAddress.gxTpr_Scriptpubkey_address;
            AV49oneUsedTransactionFromFile.gxTpr_N = AV48oneUsedServiceAddress.gxTpr_N;
            AV49oneUsedTransactionFromFile.gxTpr_Value = AV48oneUsedServiceAddress.gxTpr_Value;
            AV47oneTransactionFromFile.gxTpr_Usedin.gxTpr_Usedto.Add(AV49oneUsedTransactionFromFile, 0);
            AV73GXV7 = (int)(AV73GXV7+1);
         }
         AV33StoredTransactions.gxTpr_Transaction.Add(AV47oneTransactionFromFile, 0);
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
         AV33StoredTransactions = new GeneXus.Programs.wallet.SdtStoredTransactions(context);
         AV13error = "";
         AV62dropError = "";
         AV38transactionsFromService = new SdtGxTransactions(context);
         AV45transactionsFromFile = new GeneXus.Programs.wallet.SdtStoredTransactions(context);
         AV50oneTempTransactionFromFile = new GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem(context);
         AV43transaction = new SdtGxTransactionItem(context);
         AV61checkTx = new GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem(context);
         AV59tempDesctiption = "";
         AV53oneFoundTransactionFromFile = new GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem(context);
         GXt_char1 = "";
         AV47oneTransactionFromFile = new GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem(context);
         AV52one_sdt_address = new GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem(context);
         GXt_SdtSDT_Addressess_SDT_AddressessItem2 = new GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem(context);
         AV66personalFile = "";
         AV48oneUsedServiceAddress = new SdtGXUsedToItem(context);
         AV49oneUsedTransactionFromFile = new GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem_UsedIn_UsedToItem(context);
         /* GeneXus formulas. */
      }

      private int AV67GXV1 ;
      private int AV68GXV2 ;
      private int AV69GXV3 ;
      private int AV70GXV4 ;
      private int AV71GXV5 ;
      private int AV72GXV6 ;
      private int AV73GXV7 ;
      private long AV63changeChain ;
      private long AV64changeIndex ;
      private string AV58transactionFileName ;
      private string AV13error ;
      private string AV62dropError ;
      private string GXt_char1 ;
      private string AV66personalFile ;
      private bool AV51found ;
      private bool AV60alreadyAdded ;
      private bool returnInSub ;
      private bool AV65isChange ;
      private string AV59tempDesctiption ;
      private SdtGxGetAddressess AV36addressess_to_look_for ;
      private GeneXus.Programs.wallet.SdtStoredTransactions AV33StoredTransactions ;
      private SdtGxTransactions AV38transactionsFromService ;
      private GeneXus.Programs.wallet.SdtStoredTransactions AV45transactionsFromFile ;
      private GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem AV50oneTempTransactionFromFile ;
      private SdtGxTransactionItem AV43transaction ;
      private GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem AV61checkTx ;
      private GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem AV53oneFoundTransactionFromFile ;
      private GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem AV47oneTransactionFromFile ;
      private GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem AV52one_sdt_address ;
      private GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem GXt_SdtSDT_Addressess_SDT_AddressessItem2 ;
      private SdtGXUsedToItem AV48oneUsedServiceAddress ;
      private GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem_UsedIn_UsedToItem AV49oneUsedTransactionFromFile ;
      private GeneXus.Programs.wallet.SdtStoredTransactions aP2_StoredTransactions ;
      private string aP3_error ;
   }

}
