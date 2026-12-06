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
namespace GeneXus.Programs.hsm {
   public class getpubkey : GXProcedure
   {
      public getpubkey( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public getpubkey( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( short aP0_index ,
                           out string aP1_pubKey ,
                           out int aP2_generation ,
                           out string aP3_error )
      {
         this.AV8index = aP0_index;
         this.AV9pubKey = "" ;
         this.AV13generation = 0 ;
         this.AV11error = "" ;
         initialize();
         ExecuteImpl();
         aP1_pubKey=this.AV9pubKey;
         aP2_generation=this.AV13generation;
         aP3_error=this.AV11error;
      }

      public string executeUdp( short aP0_index ,
                                out string aP1_pubKey ,
                                out int aP2_generation )
      {
         execute(aP0_index, out aP1_pubKey, out aP2_generation, out aP3_error);
         return AV11error ;
      }

      public void executeSubmit( short aP0_index ,
                                 out string aP1_pubKey ,
                                 out int aP2_generation ,
                                 out string aP3_error )
      {
         this.AV8index = aP0_index;
         this.AV9pubKey = "" ;
         this.AV13generation = 0 ;
         this.AV11error = "" ;
         SubmitImpl();
         aP1_pubKey=this.AV9pubKey;
         aP2_generation=this.AV13generation;
         aP3_error=this.AV11error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_char1 = AV12credentials;
         new GeneXus.Programs.hsm.getcredentials(context ).execute( out  GXt_char1) ;
         AV12credentials = GXt_char1;
         AV9pubKey = AV10HsmManager.getpublickey(AV12credentials, AV8index);
         AV13generation = AV10HsmManager.getlastgeneration();
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV9pubKey)) )
         {
            AV11error = AV10HsmManager.getlasterror();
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
         AV9pubKey = "";
         AV11error = "";
         AV12credentials = "";
         GXt_char1 = "";
         AV10HsmManager = new GeneXus.Programs.hsm.SdtHsmManager(context);
         /* GeneXus formulas. */
      }

      private short AV8index ;
      private int AV13generation ;
      private string AV9pubKey ;
      private string AV11error ;
      private string AV12credentials ;
      private string GXt_char1 ;
      private GeneXus.Programs.hsm.SdtHsmManager AV10HsmManager ;
      private string aP1_pubKey ;
      private int aP2_generation ;
      private string aP3_error ;
   }

}
