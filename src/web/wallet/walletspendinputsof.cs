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
   public class walletspendinputsof : GXProcedure
   {
      public walletspendinputsof( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public walletspendinputsof( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP0_transactionsToSend ,
                           out GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> aP1_inputs )
      {
         this.AV11transactionsToSend = aP0_transactionsToSend;
         this.AV9inputs = new GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput>( context, "RubyInput", "distributedcryptography") ;
         initialize();
         ExecuteImpl();
         aP1_inputs=this.AV9inputs;
      }

      public GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> executeUdp( GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP0_transactionsToSend )
      {
         execute(aP0_transactionsToSend, out aP1_inputs);
         return AV9inputs ;
      }

      public void executeSubmit( GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP0_transactionsToSend ,
                                 out GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> aP1_inputs )
      {
         this.AV11transactionsToSend = aP0_transactionsToSend;
         this.AV9inputs = new GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput>( context, "RubyInput", "distributedcryptography") ;
         SubmitImpl();
         aP1_inputs=this.AV9inputs;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV9inputs = new GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput>( context, "RubyInput", "distributedcryptography");
         AV12GXV1 = 1;
         while ( AV12GXV1 <= AV11transactionsToSend.Count )
         {
            AV10oneAddressHistory = ((GeneXus.Programs.wallet.SdtSDTAddressHistory)AV11transactionsToSend.Item(AV12GXV1));
            AV8input = new GeneXus.Programs.wallet.SdtRubyInput(context);
            AV8input.gxTpr_Txhex = AV10oneAddressHistory.gxTpr_Receivedtransactionhex;
            AV8input.gxTpr_Vout = AV10oneAddressHistory.gxTpr_Recivedn;
            AV8input.gxTpr_Chain = AV10oneAddressHistory.gxTpr_Addressgeneratedtype;
            AV8input.gxTpr_Index = AV10oneAddressHistory.gxTpr_Addresscreationsequence;
            AV9inputs.Add(AV8input, 0);
            AV12GXV1 = (int)(AV12GXV1+1);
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
         AV9inputs = new GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput>( context, "RubyInput", "distributedcryptography");
         AV10oneAddressHistory = new GeneXus.Programs.wallet.SdtSDTAddressHistory(context);
         AV8input = new GeneXus.Programs.wallet.SdtRubyInput(context);
         /* GeneXus formulas. */
      }

      private int AV12GXV1 ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> AV11transactionsToSend ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> AV9inputs ;
      private GeneXus.Programs.wallet.SdtSDTAddressHistory AV10oneAddressHistory ;
      private GeneXus.Programs.wallet.SdtRubyInput AV8input ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> aP1_inputs ;
   }

}
