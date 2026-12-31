import { Button, type ButtonProps } from 'antd';

/** The React side of ActionButton.razor: a large round button with an image icon. */
export function ImageButton({ image, className, loading, children, ...props }: ButtonProps & { image: string }) {
  return (
    <Button type="primary" shape="round" size="large" className={`${className} btn-button`} loading={loading} {...props}>
      {!loading && <img src={image} alt="" className="btn-icon" />}
      {children}
    </Button>
  );
}
