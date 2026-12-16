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
   public class cangoonline : GXProcedure
   {
      public cangoonline( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public cangoonline( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( out bool aP0_canGoOnline )
      {
         this.AV8canGoOnline = false ;
         initialize();
         ExecuteImpl();
         aP0_canGoOnline=this.AV8canGoOnline;
      }

      public bool executeUdp( )
      {
         execute(out aP0_canGoOnline);
         return AV8canGoOnline ;
      }

      public void executeSubmit( out bool aP0_canGoOnline )
      {
         this.AV8canGoOnline = false ;
         SubmitImpl();
         aP0_canGoOnline=this.AV8canGoOnline;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_SdtWallet1 = AV9wallet;
         new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
         AV9wallet = GXt_SdtWallet1;
         AV8canGoOnline = (bool)((StringUtil.StrCmp(AV9wallet.gxTpr_Wallettype, "BIP84")==0)||(StringUtil.StrCmp(AV9wallet.gxTpr_Wallettype, "BIP86")==0)||(StringUtil.StrCmp(AV9wallet.gxTpr_Keystorage, "Trezor")==0)||(StringUtil.StrCmp(AV9wallet.gxTpr_Keystorage, "Jade")==0));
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
         AV9wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         /* GeneXus formulas. */
      }

      private bool AV8canGoOnline ;
      private GeneXus.Programs.wallet.SdtWallet AV9wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private bool aP0_canGoOnline ;
   }

}
