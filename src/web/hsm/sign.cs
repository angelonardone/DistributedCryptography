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
   public class sign : GXProcedure
   {
      public sign( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public sign( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_message ,
                           short aP1_index ,
                           out string aP2_signature ,
                           out int aP3_generation ,
                           out string aP4_error )
      {
         this.AV12message = aP0_message;
         this.AV10index = aP1_index;
         this.AV14signature = "" ;
         this.AV16generation = 0 ;
         this.AV8error = "" ;
         initialize();
         ExecuteImpl();
         aP2_signature=this.AV14signature;
         aP3_generation=this.AV16generation;
         aP4_error=this.AV8error;
      }

      public string executeUdp( string aP0_message ,
                                short aP1_index ,
                                out string aP2_signature ,
                                out int aP3_generation )
      {
         execute(aP0_message, aP1_index, out aP2_signature, out aP3_generation, out aP4_error);
         return AV8error ;
      }

      public void executeSubmit( string aP0_message ,
                                 short aP1_index ,
                                 out string aP2_signature ,
                                 out int aP3_generation ,
                                 out string aP4_error )
      {
         this.AV12message = aP0_message;
         this.AV10index = aP1_index;
         this.AV14signature = "" ;
         this.AV16generation = 0 ;
         this.AV8error = "" ;
         SubmitImpl();
         aP2_signature=this.AV14signature;
         aP3_generation=this.AV16generation;
         aP4_error=this.AV8error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_char1 = AV15credentials;
         new GeneXus.Programs.hsm.getcredentials(context ).execute( out  GXt_char1) ;
         AV15credentials = GXt_char1;
         AV14signature = AV9HsmManager.sign(AV15credentials, AV12message, AV10index);
         AV16generation = AV9HsmManager.getlastgeneration();
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV14signature)) )
         {
            AV8error = AV9HsmManager.getlasterror();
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
         AV14signature = "";
         AV8error = "";
         AV15credentials = "";
         GXt_char1 = "";
         AV9HsmManager = new GeneXus.Programs.hsm.SdtHsmManager(context);
         /* GeneXus formulas. */
      }

      private short AV10index ;
      private int AV16generation ;
      private string AV14signature ;
      private string AV8error ;
      private string AV15credentials ;
      private string GXt_char1 ;
      private string AV12message ;
      private GeneXus.Programs.hsm.SdtHsmManager AV9HsmManager ;
      private string aP2_signature ;
      private int aP3_generation ;
      private string aP4_error ;
   }

}
