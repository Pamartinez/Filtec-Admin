import { Modal, Skeleton } from 'antd';
import type { Detail } from '../../ClientShared/api';
import { ImageButton } from './ImageButton';

/** `detail` is null while it loads. */
export function DetailModal({ open, detail, onClose }: { open: boolean; detail: Detail | null; onClose: () => void }) {
  return (
    <Modal
      title="Detalle del catálogo"
      open={open}
      width={600}
      centered
      destroyOnHidden
      mask={{ closable: false }}
      onCancel={onClose}
      closeIcon={<img src="img/icons8-cancel-94.png" alt="close" className="modal-close-icon" />}
      footer={
        <ImageButton id="CatalogoReact-modal-close" className="btn-close" image="img/icons8-exit-64.png" onClick={onClose}>
          Cerrar
        </ImageButton>
      }
    >
      {detail ? <DetailBody detail={detail} /> : <Skeleton active title={false} paragraph />}
    </Modal>
  );
}

function DetailBody({ detail }: { detail: Detail }) {
  return (
    <div className="cd">
      <div>
        <div className="cd-hero-top">
          <h3 className="cd-name">{detail.nombre}</h3>
          <span className={`cd-tag ${detail.esProducto ? 'cd-tag-prod' : 'cd-tag-pres'}`}>{detail.tipo}</span>
        </div>
        {detail.descripcion?.trim() && <p className="cd-desc">{detail.descripcion}</p>}
      </div>

      <div className="cd-stats">
        {detail.stats.map((stat, index) => (
          <div key={stat.label} className={`price-stat ${index === 0 ? 'is-info' : ''}`}>
            <span className="price-stat-label">{stat.label}</span>
            <span className="price-stat-value">{stat.value}</span>
          </div>
        ))}
      </div>

      <div className="cd-info">
        {detail.rows.map(row => (
          <div key={row.label} className="cd-row">
            <span className="cd-row-label">{row.label}</span>
            <span className="cd-row-value">{row.value}</span>
          </div>
        ))}
      </div>

      {detail.descuentos.length > 0 && (
        <div>
          <p className="cd-section-title">Descuentos<span className="cd-count">{detail.descuentos.length}</span></p>
          <div className="cd-disc">
            <div className="cd-disc-head">
              <span>Cantidad</span>
              <span className="cd-ta-c">Descuento</span>
              <span className="cd-ta-r">Precio</span>
            </div>
            {detail.descuentos.map(tier => (
              <div key={tier.cantidad} className="cd-disc-row">
                <span className="cd-disc-qty">{tier.cantidad}</span>
                <span className="cd-ta-c"><span className="cd-pill">{tier.descuento}</span></span>
                <span className="cd-ta-r">{tier.precio}</span>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
}
